using OfficeOpenXml;
using System.Globalization;
using System.Text.RegularExpressions;

namespace WindowBusiness.Model.AIModel
{
    public partial class DetailedProcessParameterReader
    {
        private static string NormalizeHeader(string value)
        {
            value = Regex.Replace(value, @"\([^)]*\)|（[^）]*）", "");
            return Regex.Replace(value.ToLowerInvariant(), @"[^a-z0-9]", "");
        }

        private static string HeaderText(ExcelWorksheet sheet, int row, int col)
        {
            var address = sheet.MergedCells[row, col];
            if (!string.IsNullOrEmpty(address))
            {
                var range = new ExcelAddress(address);
                return sheet.Cells[range.Start.Row, range.Start.Column].Text.Trim();
            }
            return sheet.Cells[row, col].Text.Trim();
        }

        // 返回 null 时保留旧 Step 模板的解析路径。
        public List<SampleProcessData> ReadLiquidPreparationConfig(string path)
        {
            return ReadHeaderTemplate(path, "Process_Config", true)
                ?? throw new InvalidDataException("配液仅支持新版 Process_Config 表头模板");
        }

        private List<SampleProcessData>? ReadHeaderTemplate(string path, string sheetName, bool liquidPreparation = false)
        {
            ExcelPackage.License.SetNonCommercialPersonal("yly");
            using var package = new ExcelPackage(new FileInfo(path));
            var sheet = package.Workbook.Worksheets.FirstOrDefault(s =>
                string.Equals(s.Name, sheetName, StringComparison.OrdinalIgnoreCase));
            if (sheet?.Dimension == null) throw new InvalidDataException($"缺少或为空的工作表: {sheetName}");
            if (Enumerable.Range(1, Math.Min(4, sheet.Dimension.End.Row)).Any(row =>
                Enumerable.Range(1, sheet.Dimension.End.Column).Any(col => IsStepHeader(sheet.Cells[row, col].Text.Trim()))))
                return null;

            bool config = sheetName == "Process_Config";
            int headerRows = config ? 4 : 2;
            var columns = Enumerable.Range(1, sheet.Dimension.End.Column)
                .Select(col => (Column: col, Parts: Enumerable.Range(1, headerRows)
                    .Select(row => NormalizeHeader(HeaderText(sheet, row, col))).ToArray())).ToList();
            List<int> Find(string group, string field) => columns.Where(c =>
                (group.Length == 0 || c.Parts.Contains(NormalizeHeader(group)))
                && c.Parts.Contains(NormalizeHeader(field))).Select(c => c.Column).ToList();
            int Required(string group, string field)
            {
                var found = Find(group, field);
                if (found.Count != 1)
                    throw new InvalidDataException($"{sheet.Name}: 表头 {group}/{field} 缺失或重复 ({found.Count})");
                return found[0];
            }
            var fields = new List<(string Key, int Column, string Kind)>();
            void Add(string key, string group, string field, string kind = "int") =>
                fields.Add((key, Required(group, field), kind));
            int sampleColumn = Required("", "Sample_Number");
            if (!config)
            {
                Add("Aspirate", "Aspirate", "Aspirate_Volume");
                Add("Dispense", "Dispense", "Dispense_Volume");
                Add("DispenseTime", "Spin_coating", "Dispense_Time");
                Add("CoverEnabled", "Spin_coating", "Cover", "bool");
                Add("SpinCoaterWait", "Spin_coating", "Spin_Waiting_Time");
                var spins = Find("Spin_coating", "Speed_Time_Acceleration");
                if (spins.Count == 0) throw new InvalidDataException($"{sheet.Name}: 缺少旋涂参数表头");
                for (int i = 0; i < spins.Count; i++) fields.Add(($"SpinCoat{i}", spins[i], "spin"));
                Add("VcdEnabled", "VCD", "Y/N", "bool");
                Add("VCD", "VCD", "Time_Pressure_Temperature", "triple");
                Add("AntisolventEnabled", "Antisolvent", "Y/N", "bool");
                Add("Dispense_On_SpinCoater_Time", "Antisolvent", "at_spin_coating_time");
                Add("Antisolvent_Aspirate", "Antisolvent", "Aspirate_Volume");
                Add("Antisolvent_Dispense", "Antisolvent", "Dispense_Volume");
                Add("FirstAnnealingEnabled", "Frist_Annealing", "Y/N", "bool");
                Add("Frist_Annealing0", "Frist_Annealing", "Annealing_Time");
                Add("Frist_Annealing1", "Frist_Annealing", "Temperature");
                Add("SecondAnnealingEnabled", "Second_Annealing", "Y/N", "bool");
                Add("Second_Annealing0", "Second_Annealing", "Annealing_Time");
                Add("Second_Annealing1", "Second_Annealing", "Temperature");
            }
            else
            {
                if (!liquidPreparation)
                {
                    Add("Aspirate0", "Aspirate", "LabWare_Class", "text");
                    Add("Aspirate1", "Aspirate", "Liquid_Well");
                }
                Add("DispenseHeight", "Dispense", "Dispense_Height", "decimal");
                Add("DispenseSpeed", "Dispense", "Dispense_Speed", "decimal");
                Add("DestinationLabware", "Destination", "Destination_Labware", "text");
                Add("DestinationWell", "Destination", "Destination_Well");
                var sources = columns.Where(c => c.Parts.Contains("source") && c.Parts[^1] == "sourcelabware").ToList();
                if (sources.Count == 0) throw new InvalidDataException($"{sheet.Name}: 缺少 Source 组分");
                var names = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                foreach (var source in sources)
                {
                    string name = HeaderText(sheet, 3, source.Column);
                    if (string.IsNullOrWhiteSpace(name) || !names.Add(NormalizeHeader(name)))
                        throw new InvalidDataException($"{sheet.Name}: Source 组分名称为空或重复: {name}");
                    foreach (var field in new[] { (Key: "Labware", Header: "Source_Labware", Kind: "text"),
                        (Key: "Well", Header: "Source_Well", Kind: "int"), (Key: "Volume", Header: "Volume", Kind: "decimal") })
                    {
                        var matches = columns.Where(c => c.Parts[0] == "recipeconfig" && c.Parts[1] == "source"
                            && c.Parts[2] == NormalizeHeader(name) && c.Parts[3] == NormalizeHeader(field.Header)).ToList();
                        if (matches.Count != 1)
                            throw new InvalidDataException($"{sheet.Name}: Source/{name}/{field.Header} 缺失或重复 ({matches.Count})");
                        fields.Add(($"Source:{name}:{field.Key}", matches[0].Column, field.Kind));
                    }
                }
            }
            var results = new List<SampleProcessData>();
            var seen = new HashSet<int>();
            for (int row = headerRows + 1; row <= sheet.Dimension.End.Row; row++)
            {
                string sampleText = sheet.Cells[row, sampleColumn].Text.Trim();
                if (sampleText.Length == 0 && fields.All(f => string.IsNullOrWhiteSpace(sheet.Cells[row, f.Column].Text))) continue;
                if (!int.TryParse(sampleText, out int sample) || sample <= 0 || !seen.Add(sample))
                    throw new InvalidDataException($"{sheet.Name} 第{row}行 Sample_Number 无效或重复: {sampleText}");
                var step = new StepData { StepName = sheet.Name };
                foreach (var field in fields)
                {
                    var cell = sheet.Cells[row, field.Column];
                    string value = field.Kind == "decimal" && cell.Value is IConvertible
                        ? Convert.ToString(cell.Value, CultureInfo.InvariantCulture)?.Trim() ?? string.Empty
                        : cell.Text.Trim();
                    if (liquidPreparation && field.Key.StartsWith("Source:", StringComparison.Ordinal))
                    {
                        int end = field.Key.LastIndexOf(':');
                        string volumeKey = field.Key.Substring(0, end + 1) + "Volume";
                        var volumeField = fields.First(f => f.Key == volumeKey);
                        if (decimal.TryParse(Convert.ToString(sheet.Cells[row, volumeField.Column].Value, CultureInfo.InvariantCulture), NumberStyles.Number,
                            CultureInfo.InvariantCulture, out decimal volume) && volume == 0)
                        {
                            if (field.Key.EndsWith(":Volume", StringComparison.Ordinal)) step.Parameters.Add(field.Key, "0");
                            continue;
                        }
                    }
                    bool valid;
                    if (field.Kind == "bool")
                    {
                        valid = value.Equals("Y", StringComparison.OrdinalIgnoreCase) || value.Equals("N", StringComparison.OrdinalIgnoreCase);
                        value = value.ToUpperInvariant();
                    }
                    else if (field.Kind == "spin" && value.Length == 0) continue;
                    else if (field.Kind == "spin" || field.Kind == "triple")
                    {
                        var parts = value.Split('_');
                        valid = parts.Length == 3 && parts.All(p => int.TryParse(p, out int number) && number >= 0);
                        if (valid && field.Kind == "spin" && parts.All(p => int.Parse(p) == 0)) continue;
                    }
                    else if (field.Kind == "int") valid = int.TryParse(value, out int number) && number >= 0;
                    else if (field.Kind == "decimal") valid = decimal.TryParse(value, NumberStyles.Number,
                        CultureInfo.InvariantCulture, out decimal number) && number >= 0;
                    else valid = value.Length > 0;
                    if (!valid) throw new InvalidDataException($"{sheet.Name}!{cell.Address} 样品{sample} 字段 {field.Key} 无效: {value}");
                    step.Parameters.Add(field.Key, value);
                }
                results.Add(new SampleProcessData { SampleNumber = sample, Steps = new List<StepData> { step } });
            }
            return results;
        }
    }
}
