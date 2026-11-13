using System.Collections.ObjectModel;
using System.IO;
using System.Reflection;
using WindowBusiness.Model;
using WindowBusiness.Model.AIModel;
using WindowBusiness.Model.AIModel.Services;
using WindowBusiness.Interfaces;
using WindowBusiness.Model.LogicCommandsModel;
using WindowBusiness.Model.PGACommandsModel;
using AE.MatX.Model.Enums;
using Microsoft.VisualStudio.TestTools.UnitTesting;
namespace WindowBusiness.Tests
{
    [TestClass]
    public class SchedulerEnabledFlagTests
    {
        [DataTestMethod]
        [DataRow("N", "N", "N", 20)]
        [DataRow("Y", "N", "N", 20)]
        [DataRow("N", "Y", "N", 20)]
        [DataRow("N", "N", "Y", 20)]
        [DataRow("Y", "Y", "N", 20)]
        [DataRow("Y", "N", "Y", 20)]
        [DataRow("N", "Y", "Y", 20)]
        [DataRow("Y", "Y", "Y", 20)]
        [DataRow("Y", "Y", "Y", 0)]
        public void ParsedFlags_ControlTimingAndActualLuaBools(string vcd, string first, string second, int time)
        {
            var parameters = Parse(Sample(1, vcd, first, second, time));
            var original = parameters[1];
            var vacuum = original.VacuumFlash;
            var firstAnneal = original.FristAnnealing;
            var secondAnneal = original.SecondAnnealing;
            string before = Newtonsoft.Json.JsonConvert.SerializeObject(parameters);
            Assert.AreEqual(vcd == "Y", original.VcdEnabled);
            Assert.AreEqual(first == "Y", original.FirstAnnealingEnabled);
            Assert.AreEqual(second == "Y", original.SecondAnnealingEnabled);
            var model = new SchedulerParameterModel();
            new SchedulerParameterService().SetSchedulerParameters(parameters, model);
            AssertBools(model, vcd == "Y", first == "Y" || second == "Y", second == "Y");
            int vt = vcd == "Y" && time > 0 ? time + 10 : 0;
            int ft = first == "Y" ? time : 0;
            int st = second == "Y" ? time : 0;
            Assert.AreEqual(vt.ToString(), model.VCD_time);
            Assert.AreEqual(ft.ToString(), model.anneal_time);
            Assert.AreEqual(st.ToString(), model.anneal_time_II);
            Assert.IsFalse(model.VCD_ind);
            Assert.IsFalse(model.anneal_ind);
            Assert.IsFalse(model.anneal_ind_II);
            AssertMatrix(model.ind_VCD_time, vt);
            AssertMatrix(model.ind_anneal_time, ft);
            AssertMatrix(model.ind_anneal_time_II, st);
            Assert.AreEqual(vcd == "Y" ? 1 : 0, model.VacuumFlashBySequence.Count);
            if (vcd == "Y")
            {
                var clone = model.VacuumFlashBySequence.Peek();
                Assert.AreNotSame(vacuum, clone);
                Assert.AreEqual(vacuum.Time, clone.Time);
                Assert.AreEqual(vacuum.Pressure, clone.Pressure);
                Assert.AreEqual(vacuum.Temperature, clone.Temperature);
                clone.Time = 999;
            }
            Assert.AreSame(vacuum, original.VacuumFlash);
            Assert.AreSame(firstAnneal, original.FristAnnealing);
            Assert.AreSame(secondAnneal, original.SecondAnnealing);
            Assert.AreEqual(before, Newtonsoft.Json.JsonConvert.SerializeObject(parameters));
        }

        [TestMethod]
        public void MixedFlags_KeepMatrixPositionsAndOnlyEnabledVcdEventsInQueue()
        {
            var parameters = Parse(Enumerable.Range(1, 10).Reverse().Select(i =>
                Sample(i, i == 2 || i == 9 ? "Y" : "N", i == 3 ? "Y" : "N",
                    i == 10 ? "Y" : "N", i * 10)).ToArray());
            string before = Newtonsoft.Json.JsonConvert.SerializeObject(parameters);
            var model = new SchedulerParameterModel();
            new SchedulerParameterService().SetSchedulerParameters(parameters, model);
            AssertBools(model, true, true, true);
            Assert.IsTrue(model.VCD_ind);
            Assert.IsTrue(model.anneal_ind);
            Assert.IsTrue(model.anneal_ind_II);
            Assert.AreEqual("0", model.VCD_time);
            Assert.AreEqual("0", model.anneal_time);
            Assert.AreEqual("0", model.anneal_time_II);
            AssertMatrix(model.ind_VCD_time, 0, 30, 0, 0, 0, 0, 0, 0, 100, 0);
            AssertMatrix(model.ind_anneal_time, 0, 0, 30, 0, 0, 0, 0, 0, 0, 0);
            AssertMatrix(model.ind_anneal_time_II, 0, 0, 0, 0, 0, 0, 0, 0, 0, 100);
            CollectionAssert.AreEqual(new[] { 20, 90 }, model.VacuumFlashBySequence.Select(x => x.Time).ToArray());
            var consume = typeof(AiController).GetMethod("ResolveVacuumFlash", BindingFlags.Static | BindingFlags.NonPublic)!;
            foreach (int sampleNumber in new[] { 2, 9 })
            {
                var result = (WindowBusiness.Model.DeviceCommandsModel.VacuumFlashModel)consume.Invoke(null, new object[] { model })!;
                Assert.AreEqual(sampleNumber * 10, result.Time);
                Assert.AreEqual(sampleNumber * 10 + 1, result.Pressure);
                Assert.AreNotSame<object>(parameters[sampleNumber].VacuumFlash, result);
                result.Time = 999;
            }
            Assert.AreEqual(0, model.VacuumFlashBySequence.Count);
            Assert.IsNull(consume.Invoke(null, new object[] { model }));
            Assert.AreEqual(before, Newtonsoft.Json.JsonConvert.SerializeObject(parameters));
        }

        [TestMethod]
        public void DisabledValues_DoNotAffectUniformityOrTiming()
        {
            var parameters = Parse(Sample(1, "N", "N", "N", 10), Sample(2, "N", "N", "N", 90));
            var model = new SchedulerParameterModel();
            new SchedulerParameterService().SetSchedulerParameters(parameters, model);
            AssertBools(model, false, false, false);
            Assert.IsFalse(model.VCD_ind);
            Assert.IsFalse(model.anneal_ind);
            Assert.IsFalse(model.anneal_ind_II);
            Assert.AreEqual("0", model.VCD_time);
            Assert.AreEqual("0", model.anneal_time);
            Assert.AreEqual("0", model.anneal_time_II);
            AssertMatrix(model.ind_VCD_time, 0, 0);
            AssertMatrix(model.ind_anneal_time, 0, 0);
            AssertMatrix(model.ind_anneal_time_II, 0, 0);
            Assert.AreEqual(0, model.VacuumFlashBySequence.Count);
        }

        private static DetailedProcessParameterReader.SampleProcessData Sample(int number, string vcd, string first, string second, int time) => new()
        {
            SampleNumber = number,
            Steps = new()
            {
                new DetailedProcessParameterReader.StepData
                {
                    StepName = "Process_Parameters",
                    Parameters = new()
                    {
                        ["VcdEnabled"] = vcd, ["FirstAnnealingEnabled"] = first, ["SecondAnnealingEnabled"] = second,
                        ["VCD"] = $"{time}_{(time == 0 ? 0 : time + 1)}_{(time == 0 ? 0 : time + 2)}",
                        ["Frist_Annealing0"] = time.ToString(), ["Frist_Annealing1"] = (time == 0 ? 0 : 100).ToString(),
                        ["Second_Annealing0"] = time.ToString(), ["Second_Annealing1"] = (time == 0 ? 0 : 150).ToString()
                    }
                }
            }
        };

        private static Dictionary<int, ProcessParameters> Parse(params DetailedProcessParameterReader.SampleProcessData[] samples)
        {
            IExcelDataParserService parser = new ExcelDataParserService();
            var parameters = new Dictionary<int, ProcessParameters>();
            parser.ParseProcessParameters(samples.ToList(), parameters);
            return parameters;
        }

        private static void AssertMatrix(List<List<int>> actual, params int[] values)
        {
            int rows = (values.Length + 7) / 8;
            Assert.AreEqual(rows, actual.Count);
            Assert.IsTrue(actual.All(row => row.Count == 8));
            CollectionAssert.AreEqual(values.Concat(Enumerable.Repeat(0, rows * 8 - values.Length)).ToArray(),
                actual.SelectMany(row => row).ToArray());
        }

        private static void AssertBools(SchedulerParameterModel model, bool vcd, bool anneal, bool twice)
        {
            const string template = """
                device_configure_parameters = {
                    num_of_glass = 1,
                    carrier_level = 1,
                    tip_style_ul = 200,
                    liquid_zone = 1,
                    tip_style_ul_II = 200,
                    liquid_zone_II = 1,
                    ind_liquid_volume = {{0}},
                    ind_liquid_volume_II = {{0}}
                }
                basic_assignments = {
                    anneal_bool = false,
                    anneal_twice = false,
                    antisolvent = false,
                    dynamic_coating_bool = false,
                    VCD_bool = false
                }
                process_temporal_parameters = {
                    ind_wait_time = {{0}},
                    ind_coat_time = {{0}},
                    ind_VCD_time = {{0}},
                    ind_anneal_time = {{0}},
                    ind_anneal_time_II = {{0}},
                    ind_antisolvent_at_coat_time = {{0}}
                }
                """;
            var apply = typeof(SchedulerFileService).GetMethod("ApplyLuaParameters", BindingFlags.Instance | BindingFlags.NonPublic)!;
            string lua = (string)apply.Invoke(new SchedulerFileService(), new object[] { template, model, 0 })!;
            foreach (var expected in new[] { ("VCD_bool", vcd), ("anneal_bool", anneal), ("anneal_twice", twice) })
            {
                string pattern = $@"\b{expected.Item1}\s*=\s*{expected.Item2.ToString().ToLowerInvariant()}\b";
                Assert.IsTrue(System.Text.RegularExpressions.Regex.IsMatch(lua, pattern), lua);
            }
            Assert.AreEqual(vcd, model.VCD_bool);
            Assert.AreEqual(anneal, model.anneal_bool);
            Assert.AreEqual(twice, model.anneal_twice);
        }
    }

    [TestClass]
    public class SchedulerFileServiceTests
    {
        [TestMethod]
        public void WorkTable_MoveUsesReferenceDeltaAndDoesNotMutateCalibration()
        {
            var plates = WorkTableTestLayout();
            AE.MatX.Model.Models.WorkTableLayoutSnapshot.PrepareLegacyLayout(plates, new Dictionary<string, AE.MatX.Model.Models.WorkTableReference>
            {
                ["200µL"] = new() { Lane = 0, Position = 0 }
            });
            string id = plates[0].LabwareModels[0].LabwareInstanceId;
            var item = plates[0].LabwareModels[0];
            plates[0].LabwareModels[0] = new() { Type = "Default", Position = 0 };
            item.Position = 2;
            plates[1].LabwareModels[2] = item;
            var snapshot = new AE.MatX.Model.Models.WorkTableLayoutSnapshot(plates);
            var original = new AE.MatX.Model.Entities.DeviceSettingEntites.PipettingVectors.PipettingCoordinateEntity
                { SubAreaId = 1, X = 100, Y = 200, Z1 = 10, Z2 = 20, Z3 = 30 };
            var areas = new[] { new AE.MatX.Model.Entities.DeviceSettingEntites.SubAreasEntity
                { SubAreaId = 1, SubAreaName = "200µL" } };
            for (int i = 0; i < 3; i++)
            {
                var result = snapshot.ResolveCoordinate("200µL", areas, new[] { original });
                Assert.AreEqual(250f, result.X);
                Assert.AreEqual(390f, result.Y);
                Assert.AreEqual(20f, result.Z2!.Value);
                Assert.AreNotSame(original, result);
            }
            Assert.AreEqual(100f, original.X);
            Assert.AreEqual(200f, original.Y);
            Assert.AreEqual(id, snapshot.ResolveStateKey("200µL"));
            Assert.AreEqual("200µL", snapshot.ResolveAreaName(id));
            item.Position = 3;
            Assert.AreEqual(390f, snapshot.ResolveCoordinate(id, areas, new[] { original }).Y);
        }

        [TestMethod]
        public void WorkTable_RejectsMissingAndAmbiguousLabware()
        {
            var plates = WorkTableTestLayout();
            AE.MatX.Model.Models.WorkTableLayoutSnapshot.PrepareLegacyLayout(plates, new Dictionary<string, AE.MatX.Model.Models.WorkTableReference>
            {
                ["200µL"] = new() { Lane = 0, Position = 0 }
            });
            var snapshot = new AE.MatX.Model.Models.WorkTableLayoutSnapshot(plates);
            Assert.ThrowsException<InvalidOperationException>(() => snapshot.ResolveStateKey("50µL"));
            plates[1].LabwareModels[0] = new() { Type = "200µL", Position = 0, LabwareInstanceId = "second" };
            snapshot = new AE.MatX.Model.Models.WorkTableLayoutSnapshot(plates);
            Assert.ThrowsException<InvalidOperationException>(() => snapshot.ResolveStateKey("200µL"));
            Assert.AreEqual("second", snapshot.ResolveStateKey("second"));
            Assert.AreEqual("GarbageBox", snapshot.ResolveAreaName("GarbageBox"));
        }

        [TestMethod]
        public void WorkTable_ReferencesAndInstanceSurviveSerializationAndReload()
        {
            var plates = WorkTableTestLayout();
            AE.MatX.Model.Models.WorkTableLayoutSnapshot.PrepareLegacyLayout(plates, new Dictionary<string, AE.MatX.Model.Models.WorkTableReference>
            {
                ["200µL"] = new() { Lane = 0, Position = 0 }
            });
            var item = plates[0].LabwareModels[0];
            plates[0].LabwareModels[0] = new() { Type = "Default", Position = 0 };
            item.Position = 4;
            plates[1].LabwareModels[4] = item;
            string json = Newtonsoft.Json.JsonConvert.SerializeObject(plates);
            var loaded = Newtonsoft.Json.JsonConvert.DeserializeObject<List<AE.MatX.Model.Models.PlateModel>>(json)!;
            AE.MatX.Model.Models.WorkTableLayoutSnapshot.PrepareLegacyLayout(loaded);
            Assert.AreEqual(item.LabwareInstanceId, loaded[1].LabwareModels[4].LabwareInstanceId);
            Assert.AreEqual("Default", loaded[0].LabwareModels[0].Type);
            Assert.AreEqual(0, loaded[0].CalibrationReferences["200µL"].Lane);
            Assert.AreEqual(0, loaded[0].CalibrationReferences["200µL"].Position);
            _ = new AE.MatX.Model.Models.WorkTableLayoutSnapshot(loaded);
        }

        [TestMethod]
        public void WorkTable_LegacyReferencesRequireExplicitConfirmation()
        {
            var plates = WorkTableTestLayout();
            string before = Newtonsoft.Json.JsonConvert.SerializeObject(plates);
            var error = Assert.ThrowsException<InvalidOperationException>(() =>
                AE.MatX.Model.Models.WorkTableLayoutSnapshot.PrepareLegacyLayout(plates));
            Assert.AreEqual("工作台标定参考未经确认，请在工作台重新指定原标定物理槽位后保存", error.Message);
            Assert.AreEqual(before, Newtonsoft.Json.JsonConvert.SerializeObject(plates));
        }

        [TestMethod]
        public void WorkTable_ThreeLaneMigrationPreservesAllLabwareWhenPreferredSlotsAreOccupied()
        {
            var plates = WorkTableTestLayout();
            plates[0].LabwareModels[0].Type = "50µL";
            plates[1].LabwareModels[1].Type = "4ml 96-well Microplate";
            plates[1].LabwareModels[2].Type = "1000µL";
            plates.Add(new() { Name = "Lane3", LabwareModels = new()
            {
                new() { Type = "200µL", Position = 0 },
                new() { Type = "6-well Reagent Rack", Position = 1 },
                new() { Type = "12-well Reagent Rack", Position = 2 }
            } });
            var original = plates.SelectMany(p => p.LabwareModels)
                .Where(p => AE.MatX.Model.Models.WorkTableLayoutSnapshot.IsMovable(p.Type)).ToArray();

            var confirmedReferences = new Dictionary<string, AE.MatX.Model.Models.WorkTableReference>
            {
                ["50µL"] = new() { Lane = 0, Position = 0 },
                ["200µL"] = new() { Lane = 0, Position = 1 },
                ["1000µL"] = new() { Lane = 1, Position = 0 },
                ["4ml 96-well Microplate"] = new() { Lane = 1, Position = 1 },
                ["6-well Reagent Rack"] = new() { Lane = 1, Position = 2 },
                ["12-well Reagent Rack"] = new() { Lane = 1, Position = 3 }
            };
            AE.MatX.Model.Models.WorkTableLayoutSnapshot.PrepareLegacyLayout(plates, confirmedReferences);

            var visible = plates.Take(2).SelectMany(p => p.LabwareModels)
                .Where(p => AE.MatX.Model.Models.WorkTableLayoutSnapshot.IsMovable(p.Type)).ToArray();
            CollectionAssert.AreEquivalent(original, visible);
            Assert.IsTrue(plates[2].LabwareModels.All(p => p.Type == "Default"));
            Assert.AreEqual("50µL", plates[0].LabwareModels[0].Type);
            Assert.AreEqual("4ml 96-well Microplate", plates[1].LabwareModels[1].Type);
            Assert.AreEqual("1000µL", plates[1].LabwareModels[2].Type);
            Assert.AreEqual(0, plates[0].CalibrationReferences["200µL"].Lane);
            Assert.AreNotEqual(2, plates[0].CalibrationReferences["200µL"].Lane);
            Assert.AreEqual(1, plates[0].CalibrationReferences["200µL"].Position);
            var snapshot = new AE.MatX.Model.Models.WorkTableLayoutSnapshot(plates);
            foreach (var item in original) Assert.AreEqual(item.LabwareInstanceId, snapshot.ResolveStateKey(item.Type));
        }

        [TestMethod]
        public void WorkTable_LegacyMigrationRejectsInsufficientVisibleSlotsWithoutLosingLabware()
        {
            var plates = WorkTableTestLayout();
            plates[0].LabwareModels[1].Type = "50µL";
            foreach (var item in plates[1].LabwareModels) item.Type = "GarbageBox";
            plates.Add(new() { Name = "Lane3", LabwareModels = new()
                { new() { Type = "6-well Reagent Rack", Position = 0 } } });
            string before = Newtonsoft.Json.JsonConvert.SerializeObject(plates);

            var confirmedReferences = new Dictionary<string, AE.MatX.Model.Models.WorkTableReference>
            {
                ["200µL"] = new() { Lane = 0, Position = 0 },
                ["50µL"] = new() { Lane = 0, Position = 1 },
                ["6-well Reagent Rack"] = new() { Lane = 1, Position = 0 }
            };
            var error = Assert.ThrowsException<InvalidOperationException>(() =>
                AE.MatX.Model.Models.WorkTableLayoutSnapshot.PrepareLegacyLayout(plates, confirmedReferences));

            StringAssert.Contains(error.Message, "空槽不足");
            Assert.AreEqual(before, Newtonsoft.Json.JsonConvert.SerializeObject(plates));
        }

        [TestMethod]
        public void WorkTable_VersionOneLaneTwoReferenceRequiresExplicitCorrection()
        {
            var plates = WorkTableTestLayout();
            plates[0].LayoutVersion = 1;
            plates[0].CalibrationReferences["200µL"] = new() { Lane = 2, Position = 0 };
            plates[0].LabwareModels[0].LabwareInstanceId = "existing-instance";
            string before = Newtonsoft.Json.JsonConvert.SerializeObject(plates);

            Assert.ThrowsException<InvalidOperationException>(() =>
                AE.MatX.Model.Models.WorkTableLayoutSnapshot.PrepareLegacyLayout(plates));
            Assert.ThrowsException<InvalidOperationException>(() =>
                new AE.MatX.Model.Models.WorkTableLayoutSnapshot(plates));

            Assert.AreEqual(before, Newtonsoft.Json.JsonConvert.SerializeObject(plates));
        }

        [TestMethod]
        public void WorkTable_VersionOneCorrectionPreservesPlacementInstanceAndCalibration()
        {
            var plates = WorkTableTestLayout();
            plates[0].LayoutVersion = 1;
            var oldReferences = plates[0].CalibrationReferences;
            oldReferences["200µL"] = new() { Lane = 2, Position = 0 };
            var item = plates[0].LabwareModels[0];
            item.LabwareInstanceId = "existing-instance";
            plates[0].LabwareModels[0] = new() { Type = "Default", Position = 0 };
            item.Position = 1;
            plates[0].LabwareModels[1] = item;
            var confirmedReferences = new Dictionary<string, AE.MatX.Model.Models.WorkTableReference>
            {
                ["200µL"] = new() { Lane = 0, Position = 0 }
            };
            string beforeReferences = Newtonsoft.Json.JsonConvert.SerializeObject(confirmedReferences);
            string beforeOldReferences = Newtonsoft.Json.JsonConvert.SerializeObject(oldReferences);
            var original = new AE.MatX.Model.Entities.DeviceSettingEntites.PipettingVectors.PipettingCoordinateEntity
                { SubAreaId = 1, X = 100, Y = 200, Z1 = 10, Z2 = 20, Z3 = 30 };
            string beforeCoordinate = Newtonsoft.Json.JsonConvert.SerializeObject(original);
            var areas = new[] { new AE.MatX.Model.Entities.DeviceSettingEntites.SubAreasEntity
                { SubAreaId = 1, SubAreaName = "200µL" } };

            AE.MatX.Model.Models.WorkTableLayoutSnapshot.PrepareLegacyLayout(plates, confirmedReferences);

            Assert.AreEqual(2, plates[0].LayoutVersion);
            Assert.AreSame(item, plates[0].LabwareModels[1]);
            Assert.AreEqual("Default", plates[0].LabwareModels[0].Type);
            Assert.AreEqual(1, item.Position);
            Assert.AreEqual("existing-instance", item.LabwareInstanceId);
            Assert.AreEqual(0, plates[0].CalibrationReferences["200µL"].Lane);
            Assert.AreEqual(0, plates[0].CalibrationReferences["200µL"].Position);
            Assert.AreNotSame(confirmedReferences, plates[0].CalibrationReferences);
            Assert.AreNotSame(confirmedReferences["200µL"], plates[0].CalibrationReferences["200µL"]);
            Assert.AreNotSame(oldReferences, plates[0].CalibrationReferences);
            var snapshot = new AE.MatX.Model.Models.WorkTableLayoutSnapshot(plates);
            var result = snapshot.ResolveCoordinate(item.LabwareInstanceId, areas, new[] { original });
            Assert.AreEqual(100f, result.X);
            Assert.AreEqual(295f, result.Y);
            Assert.AreNotSame(original, result);
            Assert.AreEqual(beforeCoordinate, Newtonsoft.Json.JsonConvert.SerializeObject(original));
            Assert.AreEqual(beforeReferences, Newtonsoft.Json.JsonConvert.SerializeObject(confirmedReferences));
            Assert.AreEqual(beforeOldReferences, Newtonsoft.Json.JsonConvert.SerializeObject(oldReferences));
        }

        [TestMethod]
        public void WorkTable_VersionTwoReloadAndDragDoNotResetReferences()
        {
            var plates = WorkTableTestLayout();
            AE.MatX.Model.Models.WorkTableLayoutSnapshot.PrepareLegacyLayout(plates,
                new Dictionary<string, AE.MatX.Model.Models.WorkTableReference>
                {
                    ["200µL"] = new() { Lane = 0, Position = 0 }
                });
            string json = Newtonsoft.Json.JsonConvert.SerializeObject(plates);
            var loaded = Newtonsoft.Json.JsonConvert.DeserializeObject<List<AE.MatX.Model.Models.PlateModel>>(json)!;
            var references = loaded[0].CalibrationReferences;
            var reference = references["200µL"];
            var item = loaded[0].LabwareModels[0];
            string id = item.LabwareInstanceId;
            loaded[0].LabwareModels[0] = new() { Type = "Default", Position = 0 };
            item.Position = 3;
            loaded[1].LabwareModels[3] = item;
            string before = Newtonsoft.Json.JsonConvert.SerializeObject(loaded);

            AE.MatX.Model.Models.WorkTableLayoutSnapshot.PrepareLegacyLayout(loaded);

            Assert.AreEqual(2, loaded[0].LayoutVersion);
            Assert.AreEqual(before, Newtonsoft.Json.JsonConvert.SerializeObject(loaded));
            Assert.AreSame(references, loaded[0].CalibrationReferences);
            Assert.AreSame(reference, loaded[0].CalibrationReferences["200µL"]);
            Assert.AreEqual(0, reference.Lane);
            Assert.AreEqual(0, reference.Position);
            Assert.AreSame(item, loaded[1].LabwareModels[3]);
            Assert.AreEqual(id, item.LabwareInstanceId);
            var snapshot = new AE.MatX.Model.Models.WorkTableLayoutSnapshot(loaded);
            Assert.AreEqual(id, snapshot.ResolveStateKey("200µL"));
        }

        [DataTestMethod]
        [DataRow(2, 0)]
        [DataRow(0, -1)]
        [DataRow(0, 2)]
        [DataRow(1, 5)]
        public void WorkTable_RejectsInvalidReferencesEvenForUnplacedTypes(int lane, int position)
        {
            var plates = WorkTableTestLayout();
            var confirmedReferences = new Dictionary<string, AE.MatX.Model.Models.WorkTableReference>
            {
                ["200µL"] = new() { Lane = 0, Position = 0 },
                ["50µL"] = new() { Lane = lane, Position = position }
            };
            string before = Newtonsoft.Json.JsonConvert.SerializeObject(plates);
            string beforeReferences = Newtonsoft.Json.JsonConvert.SerializeObject(confirmedReferences);

            Assert.ThrowsException<InvalidOperationException>(() =>
                AE.MatX.Model.Models.WorkTableLayoutSnapshot.PrepareLegacyLayout(plates, confirmedReferences));
            Assert.AreEqual(before, Newtonsoft.Json.JsonConvert.SerializeObject(plates));
            Assert.AreEqual(beforeReferences, Newtonsoft.Json.JsonConvert.SerializeObject(confirmedReferences));

            plates[0].LayoutVersion = 2;
            plates[0].LabwareModels[0].LabwareInstanceId = "existing-instance";
            plates[0].CalibrationReferences = confirmedReferences;
            Assert.ThrowsException<InvalidOperationException>(() =>
                new AE.MatX.Model.Models.WorkTableLayoutSnapshot(plates));
        }

        [DataTestMethod]
        [DataRow("50µL", 0, true)]
        [DataRow("200µL", 0, true)]
        [DataRow("1000µL", 0, true)]
        [DataRow("200µL", 1, false)]
        [DataRow("4ml 96-well Microplate", 0, false)]
        [DataRow("6-well Reagent Rack", 0, false)]
        [DataRow("12-well Reagent Rack", 0, false)]
        public void WorkTable_DeleteOnlyAllowsFirstLaneTipBoxes(string type, int lane, bool allowed)
        {
            var previous = WorkTableTestLayout();
            previous[lane].LabwareModels[0] = new()
            {
                Type = type, Position = 0, LabwareInstanceId = "deleted-instance"
            };
            var updated = Newtonsoft.Json.JsonConvert.DeserializeObject<List<AE.MatX.Model.Models.PlateModel>>(
                Newtonsoft.Json.JsonConvert.SerializeObject(previous))!;
            updated[lane].LabwareModels[0] = new() { Type = "Default", Position = 0 };
            var validate = typeof(AE.MatX.Service.DataService.DataCenter).GetMethod(
                "EnsureFixedWorkTableItemsUnchanged", BindingFlags.Static | BindingFlags.NonPublic)!;

            if (allowed)
            {
                validate.Invoke(null, new object[] { previous, updated });
                Assert.AreEqual(previous[lane].LabwareModels.Count, updated[lane].LabwareModels.Count);
            }
            else
            {
                var error = Assert.ThrowsException<TargetInvocationException>(() =>
                    validate.Invoke(null, new object[] { previous, updated }));
                Assert.IsInstanceOfType<InvalidOperationException>(error.InnerException);
            }
        }

        private static List<AE.MatX.Model.Models.PlateModel> WorkTableTestLayout()
        {
            return new()
            {
                new() { Name = "Lane1", LabwareModels = new()
                    { new() { Type = "200µL", Position = 0 }, new() { Type = "Default", Position = 1 } } },
                new() { Name = "Lane2", LabwareModels = new(Enumerable.Range(0, 5).Select(i =>
                    new AE.MatX.Model.Models.LabwareModel { Type = "Default", Position = i })) }
            };
        }

        [TestMethod]
        public void NodeValidation_ReportsAllFailedNodesAndContextErrors()
        {
            var parent = new WindowBusiness.Model.LogicCommandsModel.GroupModel
            {
                Comment = "样品组", IsVerification = false, ErrorMsg = "父节点参数无效"
            };
            var child = new WindowBusiness.Model.LogicCommandsModel.GroupModel
            {
                Comment = "子节点", IsVerification = false, ErrorMsg = "缺少来源\r\n缺少目标"
            };
            var sibling = new WindowBusiness.Model.LogicCommandsModel.GroupModel { IsVerification = false };
            parent.Children.Add(child);
            var nodes = new ObservableCollection<TreeNodeBase> { parent, sibling };
            Assert.IsFalse(TreeHelper<TreeNodeBase>.IsCanExecuted(nodes, out string message));
            StringAssert.Contains(message, "共 3 个节点");
            StringAssert.Contains(message, "主流程 → [1] 样品组 → [1] 子节点");
            StringAssert.Contains(message, child.Uid);
            StringAssert.Contains(message, sibling.Uid);
            StringAssert.Contains(message, "缺少来源；缺少目标");
            StringAssert.Contains(message, "未提供错误原因");

            var orphan = new WindowBusiness.Model.LogicCommandsModel.ElseModel();
            nodes = new ObservableCollection<TreeNodeBase> { orphan };
            Assert.IsFalse(TreeHelper<TreeNodeBase>.IsCanExecuted(nodes, out message));
            StringAssert.Contains(message, "Else 必须紧邻同层 If");
            nodes.Clear();
            nodes.Add(new WindowBusiness.Model.LogicCommandsModel.GroupModel());
            Assert.IsTrue(TreeHelper<TreeNodeBase>.IsCanExecuted(nodes, out message));
            Assert.AreEqual(string.Empty, message);
            Assert.IsTrue(TreeHelper<TreeNodeBase>.IsCanExecuted(nodes));
        }

        [TestMethod]
        public void NodeValidation_LogsAllFailuresButLimitsPopupPreview()
        {
            var previous = AE.MatX.Model.DelegateCenter.AddLog;
            var logs = new List<string>();
            try
            {
                AE.MatX.Model.DelegateCenter.AddLog = (_, message, _) => logs.Add(message);
                var nodes = new ObservableCollection<TreeNodeBase>(Enumerable.Range(1, 7).Select(i =>
                    new WindowBusiness.Model.LogicCommandsModel.GroupModel
                    {
                        Comment = $"错误节点{i}", IsVerification = false, ErrorMsg = $"参数错误{i}"
                    }));
                Assert.IsFalse(TreeHelper<TreeNodeBase>.IsCanExecuted(nodes, out string message));
                Assert.AreEqual(8, logs.Count);
                StringAssert.Contains(logs[7], nodes[6].Uid);
                StringAssert.Contains(logs[7], "参数错误7");
                Assert.IsFalse(message.Contains(nodes[6].Uid));
                StringAssert.Contains(message, "其余错误");
                Assert.IsTrue(logs.All(line => !line.Contains('\n') && !line.Contains('\r')));
            }
            finally { AE.MatX.Model.DelegateCenter.AddLog = previous; }
        }

        [TestMethod]
        public void AsyncContext_RunningWaitPublishesTipsBeforeAspirate()
        {
            var get = AsyncContextGetTips();
            var definition = AsyncContextTask("GetTips", get);
            var start = AsyncContextCall("GetTips", SubroutineType.Running);
            var wait = AsyncContextCall("GetTips", SubroutineType.Wait);
            var aspirate = AsyncContextAspirate();
            var nodes = new ObservableCollection<TreeNodeBase> { definition, start, wait, aspirate };

            TreeHelper<TreeNodeBase>.ValidateContext(nodes);

            foreach (var node in new TreeNodeBase[] { definition, get, start, wait, aspirate })
                Assert.AreEqual(string.Empty, node.ContextError, node.GetType().Name);
            Assert.IsTrue(TreeHelper<TreeNodeBase>.IsCanExecuted(nodes, out string message), message);
        }

        [TestMethod]
        public void AsyncContext_AspirateBeforeWaitRejectsPendingPipettorTask()
        {
            var definition = AsyncContextTask("GetTips", AsyncContextGetTips());
            var start = AsyncContextCall("GetTips", SubroutineType.Running);
            var aspirate = AsyncContextAspirate();
            var nodes = new ObservableCollection<TreeNodeBase>
            {
                definition, start, aspirate, AsyncContextCall("GetTips", SubroutineType.Wait)
            };

            Assert.IsFalse(TreeHelper<TreeNodeBase>.IsCanExecuted(nodes, out string message));
            StringAssert.Contains(aspirate.ContextError, "尚未等待任务 GetTips 完成");
            StringAssert.Contains(message, aspirate.Uid);
            Assert.AreEqual(string.Empty, start.ContextError);
        }

        [TestMethod]
        public void AsyncContext_UnwaitedPipettorTaskIsAllowedAtEnd()
        {
            var start = AsyncContextCall("GetTips", SubroutineType.Running);
            var nodes = new ObservableCollection<TreeNodeBase>
            {
                AsyncContextTask("GetTips", AsyncContextGetTips()), start
            };

            Assert.IsTrue(TreeHelper<TreeNodeBase>.IsCanExecuted(nodes, out string message), message);
            Assert.AreEqual(string.Empty, start.ContextError);
        }

        [TestMethod]
        public void AsyncContext_DefinitionAloneDoesNotInstallTips()
        {
            var get = AsyncContextGetTips();
            var definition = AsyncContextTask("GetTips", get);
            var nodes = new ObservableCollection<TreeNodeBase> { definition };
            Assert.IsTrue(TreeHelper<TreeNodeBase>.IsCanExecuted(nodes, out string message), message);

            var aspirate = AsyncContextAspirate();
            nodes.Add(aspirate);
            TreeHelper<TreeNodeBase>.ValidateContext(nodes);

            Assert.AreEqual(string.Empty, get.ContextError);
            StringAssert.Contains(aspirate.ContextError, "未安装吸头");
        }

        [TestMethod]
        public void AsyncContext_WaitWithoutRunningDoesNotPublishTips()
        {
            var wait = AsyncContextCall("GetTips", SubroutineType.Wait);
            var aspirate = AsyncContextAspirate();
            var nodes = new ObservableCollection<TreeNodeBase>
            {
                AsyncContextTask("GetTips", AsyncContextGetTips()), wait, aspirate
            };

            TreeHelper<TreeNodeBase>.ValidateContext(nodes);

            StringAssert.Contains(wait.ContextError, "尚未启动");
            StringAssert.Contains(aspirate.ContextError, "未安装吸头");
        }

        [TestMethod]
        public void AsyncContext_RunningValidatesCapacityInsideTaskBody()
        {
            var aspirate = AsyncContextAspirate(201);
            var nodes = new ObservableCollection<TreeNodeBase>
            {
                AsyncContextTask("OverCapacity", AsyncContextGetTips(), aspirate),
                AsyncContextCall("OverCapacity", SubroutineType.Running),
                AsyncContextCall("OverCapacity", SubroutineType.Wait)
            };

            TreeHelper<TreeNodeBase>.ValidateContext(nodes);

            StringAssert.Contains(aspirate.ContextError, "超过吸头容量 200");
            Assert.IsFalse(TreeHelper<TreeNodeBase>.IsCanExecuted(nodes, out string message));
            StringAssert.Contains(message, aspirate.Uid);
        }

        [TestMethod]
        public void AsyncContext_DuplicateDefinitionsRejectBothDefinitionsAndCall()
        {
            var first = AsyncContextTask("Duplicate", AsyncContextGetTips());
            var second = AsyncContextTask("Duplicate", AsyncContextGetTips());
            var start = AsyncContextCall("Duplicate", SubroutineType.Running);
            var nodes = new ObservableCollection<TreeNodeBase> { first, second, start };

            TreeHelper<TreeNodeBase>.ValidateContext(nodes);

            StringAssert.Contains(first.ContextError, "重复定义");
            StringAssert.Contains(second.ContextError, "重复定义");
            StringAssert.Contains(start.ContextError, "重复定义");
        }

        [DataTestMethod]
        [DataRow(false)]
        [DataRow(true)]
        public void AsyncContext_DuplicateRunningIsRejectedBeforeOrAfterWait(bool waitBeforeRestart)
        {
            var secondStart = AsyncContextCall("Task", SubroutineType.Running);
            var nodes = new ObservableCollection<TreeNodeBase>
            {
                AsyncContextTask("Task", new DropTipsModel()), AsyncContextCall("Task", SubroutineType.Running)
            };
            if (waitBeforeRestart) nodes.Add(AsyncContextCall("Task", SubroutineType.Wait));
            nodes.Add(secondStart);
            if (!waitBeforeRestart) nodes.Add(AsyncContextCall("Task", SubroutineType.Wait));

            TreeHelper<TreeNodeBase>.ValidateContext(nodes);

            StringAssert.Contains(secondStart.ContextError, "重复启动");
        }

        [DataTestMethod]
        [DataRow(false)]
        [DataRow(true)]
        public void AsyncContext_NestedOrRecursiveCallIsRejected(bool recursive)
        {
            var nested = AsyncContextCall(recursive ? "Outer" : "Inner", SubroutineType.Running);
            var nodes = new ObservableCollection<TreeNodeBase>
            {
                AsyncContextTask("Inner", AsyncContextGetTips()), AsyncContextTask("Outer", nested, new DropTipsModel()),
                AsyncContextCall("Outer", SubroutineType.Running), AsyncContextCall("Outer", SubroutineType.Wait)
            };

            TreeHelper<TreeNodeBase>.ValidateContext(nodes);

            StringAssert.Contains(nested.ContextError, "嵌套异步调用或递归调用");
        }

        [TestMethod]
        public void AsyncContext_ParallelPipettorTasksAreRejected()
        {
            var secondStart = AsyncContextCall("Second", SubroutineType.Running);
            var nodes = new ObservableCollection<TreeNodeBase>
            {
                AsyncContextTask("First", AsyncContextGetTips()),
                AsyncContextTask("Second", AsyncContextGetTips()),
                AsyncContextCall("First", SubroutineType.Running), secondStart,
                AsyncContextCall("First", SubroutineType.Wait), AsyncContextCall("Second", SubroutineType.Wait)
            };

            TreeHelper<TreeNodeBase>.ValidateContext(nodes);

            StringAssert.Contains(secondStart.ContextError, "同时操作移液器");
        }

        [TestMethod]
        public void AsyncContext_BranchPendingStateIsNotMergedWithIdleState()
        {
            var start = AsyncContextCall("Task", SubroutineType.Running);
            var otherwise = new ElseModel();
            otherwise.Children.Add(start);
            var aspirate = AsyncContextAspirate();
            var nodes = new ObservableCollection<TreeNodeBase>
            {
                AsyncContextTask("Task", new DropTipsModel()), new IfModel { Condition = "true" }, otherwise, aspirate
            };

            TreeHelper<TreeNodeBase>.ValidateContext(nodes);

            StringAssert.Contains(aspirate.ContextError, "尚未等待任务 Task 完成");
        }

        [TestMethod]
        public void AsyncContext_WaitInOnlyOneBranchLeavesOtherBranchPending()
        {
            var start = AsyncContextCall("Task", SubroutineType.Running);
            var condition = new IfModel { Condition = "true" };
            condition.Children.Add(AsyncContextCall("Task", SubroutineType.Wait));
            var aspirate = AsyncContextAspirate();
            var nodes = new ObservableCollection<TreeNodeBase>
            {
                AsyncContextTask("Task", new DropTipsModel()), start, condition, aspirate
            };

            TreeHelper<TreeNodeBase>.ValidateContext(nodes);

            StringAssert.Contains(aspirate.ContextError, "尚未等待任务 Task 完成");
        }

        [TestMethod]
        public void AsyncContext_NonPipettorTaskWaitPreservesMainFlowTipsAndVolume()
        {
            var wait = AsyncContextCall("OtherDevice", SubroutineType.Wait);
            var first = AsyncContextAspirate();
            var second = AsyncContextAspirate();
            var nodes = new ObservableCollection<TreeNodeBase>
            {
                AsyncContextTask("OtherDevice", new GroupModel()),
                AsyncContextCall("OtherDevice", SubroutineType.Running),
                AsyncContextGetTips(), first, wait, second
            };

            Assert.IsTrue(TreeHelper<TreeNodeBase>.IsCanExecuted(nodes, out string message), message);
            Assert.AreEqual(string.Empty, first.ContextError);
            Assert.AreEqual(string.Empty, second.ContextError);
            Assert.AreEqual(string.Empty, wait.ContextError);

            var overflow = AsyncContextAspirate();
            nodes.Add(overflow);
            TreeHelper<TreeNodeBase>.ValidateContext(nodes);
            StringAssert.Contains(overflow.ContextError, "超过吸头容量 200");
        }

        [DataTestMethod]
        [DataRow(false)]
        [DataRow(true)]
        public void AsyncContext_RunningInsideGroupCannotBeWaitedOutside(bool waitInsideGroup)
        {
            var start = AsyncContextCall("Task", SubroutineType.Running);
            var group = new GroupModel();
            group.Children.Add(start);
            var innerWait = AsyncContextCall("Task", SubroutineType.Wait);
            if (waitInsideGroup) group.Children.Add(innerWait);
            var outerWait = AsyncContextCall("Task", SubroutineType.Wait);
            var nodes = new ObservableCollection<TreeNodeBase>
            {
                AsyncContextTask("Task", new DropTipsModel()), group, outerWait
            };

            TreeHelper<TreeNodeBase>.ValidateContext(nodes);

            Assert.IsFalse(string.IsNullOrEmpty(outerWait.ContextError), "组外 Wait 不能引用组内启动的任务");
            if (waitInsideGroup) Assert.AreEqual(string.Empty, innerWait.ContextError);
        }

        [DataTestMethod]
        [DataRow("If")]
        [DataRow("Else")]
        [DataRow("Loop")]
        public void AsyncContext_RunningInsideControlScopeCannotBeWaitedOutside(string scope)
        {
            var start = AsyncContextCall("Task", SubroutineType.Running);
            TreeNodeBase container = scope == "Loop" ? AsyncContextLoop("i", "1")
                : scope == "If" ? new IfModel { Condition = "true" } : new ElseModel();
            container.Children.Add(start);
            var wait = AsyncContextCall("Task", SubroutineType.Wait);
            var nodes = new ObservableCollection<TreeNodeBase> { AsyncContextTask("Task", new DropTipsModel()) };
            if (scope == "Else") nodes.Add(new IfModel { Condition = "false" });
            nodes.Add(container);
            nodes.Add(wait);

            TreeHelper<TreeNodeBase>.ValidateContext(nodes);

            Assert.IsFalse(string.IsNullOrEmpty(wait.ContextError), $"{scope} 外的 Wait 不能引用其内部启动的任务");
        }

        [TestMethod]
        public void AsyncContext_OuterRunningCanBeWaitedInsideGroup()
        {
            var start = AsyncContextCall("GetTips", SubroutineType.Running);
            var wait = AsyncContextCall("GetTips", SubroutineType.Wait);
            var group = new GroupModel();
            group.Children.Add(wait);
            var aspirate = AsyncContextAspirate();
            var nodes = new ObservableCollection<TreeNodeBase>
            {
                AsyncContextTask("GetTips", AsyncContextGetTips()), start, group, aspirate
            };

            TreeHelper<TreeNodeBase>.ValidateContext(nodes);

            foreach (var node in new TreeNodeBase[] { start, group, wait, aspirate })
                Assert.AreEqual(string.Empty, node.ContextError, node.GetType().Name);
        }

        [TestMethod]
        public void AsyncContext_SameRunningNodeCanRestartAfterCompleteWaitOnEachLoopIteration()
        {
            var start = AsyncContextCall("Task", SubroutineType.Running);
            var wait = AsyncContextCall("Task", SubroutineType.Wait);
            var loop = AsyncContextLoop("i", "2");
            loop.Children.Add(start);
            loop.Children.Add(wait);
            var nodes = new ObservableCollection<TreeNodeBase> { AsyncContextTask("Task", new DropTipsModel()), loop };

            TreeHelper<TreeNodeBase>.ValidateContext(nodes);

            foreach (var node in new TreeNodeBase[] { nodes[0], loop, start, wait })
                Assert.AreEqual(string.Empty, node.ContextError, node.GetType().Name);
        }

        [TestMethod]
        public void AsyncContext_SetVariableCannotModifyCurrentLoopCounter()
        {
            var assignment = AsyncContextSetVariable("i", "0");
            var loop = AsyncContextLoop("i", "2");
            loop.Children.Add(assignment);
            var nodes = new ObservableCollection<TreeNodeBase> { loop };

            TreeHelper<TreeNodeBase>.ValidateContext(nodes);

            Assert.IsFalse(string.IsNullOrEmpty(assignment.ContextError), "不能修改当前活动循环的计数变量");
            StringAssert.Contains(assignment.ContextError, "i");
        }

        [DataTestMethod]
        [DataRow(false)]
        [DataRow(true)]
        public void AsyncContext_SetVariableCannotModifyActiveOuterLoopCounter(bool insideTask)
        {
            var assignment = AsyncContextSetVariable("outer", "0");
            var outer = AsyncContextLoop("outer", "2");
            var inner = AsyncContextLoop("inner", "2");
            outer.Children.Add(inner);
            var nodes = new ObservableCollection<TreeNodeBase>();
            if (insideTask)
            {
                nodes.Add(AsyncContextTask("Task", assignment, new DropTipsModel()));
                inner.Children.Add(AsyncContextCall("Task", SubroutineType.Running));
                inner.Children.Add(AsyncContextCall("Task", SubroutineType.Wait));
            }
            else inner.Children.Add(assignment);
            nodes.Add(outer);

            TreeHelper<TreeNodeBase>.ValidateContext(nodes);

            Assert.IsFalse(string.IsNullOrEmpty(assignment.ContextError), "不能修改仍活动的外层循环计数变量");
            StringAssert.Contains(assignment.ContextError, "outer");
        }

        [TestMethod]
        [Timeout(10000)]
        public void AsyncContext_NestedHundredThousandEmptyIterationsHitSafetyLimitQuickly()
        {
            var outer = AsyncContextLoop("outer", "100000");
            var inner = AsyncContextLoop("inner", "100000");
            outer.Children.Add(inner);
            var nodes = new ObservableCollection<TreeNodeBase> { outer };

            TreeHelper<TreeNodeBase>.ValidateContext(nodes);

            StringAssert.Contains(outer.ContextError + inner.ContextError, "安全限额");
        }

        [TestMethod]
        public void AsyncContext_ActualZeroVolumeIsStillRejected()
        {
            var aspirate = AsyncContextAspirate(0);
            var nodes = new ObservableCollection<TreeNodeBase> { AsyncContextGetTips(), aspirate };

            TreeHelper<TreeNodeBase>.ValidateContext(nodes);

            Assert.AreEqual(0, aspirate.Volume);
            StringAssert.Contains(aspirate.ContextError, "体积必须大于 0");
        }

        [TestMethod]
        public void AsyncContext_SchedulerAspirateUsesSingleEventVolume()
        {
            var method = typeof(AiController).GetMethod("GetAspirateModel", BindingFlags.Instance | BindingFlags.NonPublic)!;
            var aspirate = (AspirateModel)method.Invoke(new AiController(), new object[] { "Pip_1_Asp_100_in_Lqd_Z_1_A1" })!;

            Assert.AreEqual(InputMode.Single, aspirate.CurrentMode);
            Assert.AreEqual(100, aspirate.Volume);
            Assert.IsTrue(aspirate.Volumes.All(volume => volume == 0));
            var nodes = new ObservableCollection<TreeNodeBase> { AsyncContextGetTips(), aspirate };
            TreeHelper<TreeNodeBase>.ValidateContext(nodes);
            Assert.AreEqual(string.Empty, aspirate.ContextError);
        }

        [DataTestMethod]
        [DataRow("(i = 0) == 0", false)]
        [DataRow("++i > 0", false)]
        [DataRow("i-- > 0", false)]
        [DataRow("(i = 0) == 0", true)]
        public void AsyncContext_ExpressionCannotWriteActiveLoopCounter(string expression, bool insideTask)
        {
            var condition = new IfModel { Condition = expression };
            var loop = AsyncContextLoop("i", "2");
            var nodes = new ObservableCollection<TreeNodeBase>();
            if (insideTask)
            {
                nodes.Add(AsyncContextTask("Task", condition, new DropTipsModel()));
                loop.Children.Add(AsyncContextCall("Task", SubroutineType.Running));
                loop.Children.Add(AsyncContextCall("Task", SubroutineType.Wait));
            }
            else loop.Children.Add(condition);
            nodes.Add(loop);
            TreeHelper<TreeNodeBase>.ValidateContext(nodes);
            StringAssert.Contains(condition.ContextError, "活动循环计数变量 i");
        }

        [TestMethod]
        public void AsyncContext_VcdTasksDoNotRequireFinalWait()
        {
            var nodes = new ObservableCollection<TreeNodeBase>
            {
                AsyncContextTask("VCD101", new GroupModel()),
                AsyncContextTask("VCD102", new GroupModel()),
                AsyncContextCall("VCD101", SubroutineType.Running),
                AsyncContextCall("VCD102", SubroutineType.Running),
                AsyncContextCall("VCD101", SubroutineType.Running)
            };

            Assert.IsTrue(TreeHelper<TreeNodeBase>.IsCanExecuted(nodes, out string message), message);
            Assert.IsTrue(nodes.All(node => node.ContextError == string.Empty));
        }

        [TestMethod]
        public void AsyncContext_VcdTransCanWaitForExternalVcdTask()
        {
            var wait = AsyncContextCall("VCD101", SubroutineType.Wait);
            var group = new GroupModel();
            group.Children.Add(AsyncContextCall("VCD101", SubroutineType.Running));
            var nodes = new ObservableCollection<TreeNodeBase>
            {
                AsyncContextTask("VCD101", new GroupModel()),
                AsyncContextTask("VcdTrans100", wait),
                AsyncContextTask("TransferWrapper", AsyncContextCall("VcdTrans100", SubroutineType.Running)),
                group,
                AsyncContextCall("TransferWrapper", SubroutineType.Running),
                AsyncContextCall("VcdTrans100", SubroutineType.Wait)
            };

            Assert.IsTrue(TreeHelper<TreeNodeBase>.IsCanExecuted(nodes, out string message), message);
            Assert.AreEqual(string.Empty, wait.ContextError);
        }

        [TestMethod]
        public void AsyncContext_PureNonPipettorRecursionDoesNotRequireSafetyProof()
        {
            var nested = AsyncContextCall("Outer", SubroutineType.Running);
            var nodes = new ObservableCollection<TreeNodeBase>
            {
                AsyncContextTask("Outer", AsyncContextCall("Inner", SubroutineType.Running)),
                AsyncContextTask("Inner", nested),
                AsyncContextCall("Outer", SubroutineType.Running),
                AsyncContextCall("Inner", SubroutineType.Wait)
            };

            Assert.IsTrue(TreeHelper<TreeNodeBase>.IsCanExecuted(nodes, out string message), message);
            Assert.AreEqual(string.Empty, nested.ContextError);
        }

        [TestMethod]
        public void AsyncContext_IndirectPipettorTaskStillRejectsNestedCall()
        {
            var nested = AsyncContextCall("GetTips", SubroutineType.Running);
            var nodes = new ObservableCollection<TreeNodeBase>
            {
                AsyncContextTask("GetTips", AsyncContextGetTips()),
                AsyncContextTask("Wrapper", nested),
                AsyncContextCall("Wrapper", SubroutineType.Running)
            };

            TreeHelper<TreeNodeBase>.ValidateContext(nodes);

            StringAssert.Contains(nested.ContextError, "嵌套异步调用或递归调用");
        }

        [TestMethod]
        public void AsyncContext_NonPipettorTaskStillChecksBasicCallErrors()
        {
            var missing = AsyncContextCall("Missing", SubroutineType.Wait);
            var invalid = AsyncContextCall("VCD101", (SubroutineType)999);
            var duplicate = AsyncContextCall("Duplicate", SubroutineType.Running);
            var nodes = new ObservableCollection<TreeNodeBase>
            {
                AsyncContextTask("VCD101", new GroupModel()),
                AsyncContextTask("Duplicate", new GroupModel()),
                AsyncContextTask("Duplicate", new GroupModel()),
                AsyncContextTask("VcdTrans100", missing, invalid, duplicate),
                AsyncContextCall("VcdTrans100", SubroutineType.Running)
            };

            TreeHelper<TreeNodeBase>.ValidateContext(nodes);

            StringAssert.Contains(missing.ContextError, "找不到子程序定义");
            StringAssert.Contains(invalid.ContextError, "未选择启动或等待操作");
            StringAssert.Contains(duplicate.ContextError, "重复定义");
        }

        private static LoopModel AsyncContextLoop(string variableName, string iterations)
        {
            var previous = DelegateCenterUI.RefreshVariableModel;
            try
            {
                DelegateCenterUI.RefreshVariableModel = () => { };
                return new LoopModel { VariableName = variableName, Iterations = iterations };
            }
            finally { DelegateCenterUI.RefreshVariableModel = previous; }
        }

        private static SetVariableModel AsyncContextSetVariable(string variableName, string value)
        {
            var previous = DelegateCenterUI.RefreshVariableModel;
            try
            {
                DelegateCenterUI.RefreshVariableModel = () => { };
                return new SetVariableModel { VariableName = variableName, VariableValue = value };
            }
            finally { DelegateCenterUI.RefreshVariableModel = previous; }
        }

        private static GetTipsModel AsyncContextGetTips()
        {
            var model = new GetTipsModel();
            // 修改已有型号对象，避免调用注册全局吸头状态的属性 setter。
            model.TipTypeId.ID = 2;
            model.SelectTips = new HashSet<int> { 0 };
            return model;
        }

        private static AspirateModel AsyncContextAspirate(int volume = 100) => new()
        {
            CurrentMode = InputMode.Single,
            Volume = volume,
            SelectTips = new HashSet<int> { 0 },
            LabWare = "4ml 96-well Microplate",
            LiquidClass = "Water",
            SelectWell = new Dictionary<int, int> { [1] = 1 }
        };

        private static SubroutineModel AsyncContextTask(string name, params TreeNodeBase[] body) => new()
        {
            Name = name,
            Children = new ObservableCollection<TreeNodeBase>(body)
        };

        private static SubroutineExecuteModel AsyncContextCall(string name, SubroutineType type) => new()
        {
            TaskName = name,
            SubroutineType = type
        };

        [TestMethod]
        public void ParseSchedulingModel_SetsMarkedStateDynamically()
        {
            var service = new SchedulerFileService();
            var content = """
%  Init/Marked:   1/1
<Alphabet>
Transfer_A Coat_1 Heat_1
</Alphabet>
<TransRel>
1 Transfer_A 2
2 Transfer_A_fn 3
3 Coat_1 4
4 Heat_1 5
</TransRel>
""";

            var model = InvokeParseSchedulingModel(service, content);

            Assert.AreEqual(1, model.InitialState);
            Assert.AreEqual(4, model.MarkedState);
        }

        [TestMethod]
        public void ParseSchedulingModel_MatchesSameTransferFnAndSkipsOtherTransferFn()
        {
            var service = new SchedulerFileService();
            var content = """
%  Init/Marked:   1/1
<Alphabet>
Transfer_A Transfer_B_fn AirPurge_1 Pip_1_Asp_100_in_Lqd_Z_1_A1 Transfer_A_fn Coat_1
</Alphabet>
<TransRel>
1 Transfer_A 2
2 Time_1_second 3
3 Transfer_B_fn 4
4 AirPurge_1 5
5 Pip_1_Asp_100_in_Lqd_Z_1_A1 6
6 Transfer_A_fn 7
7 Coat_1 8
8 Coat_1_fn 9
</TransRel>
""";

            var model = InvokeParseSchedulingModel(service, content);

            CollectionAssert.AreEqual(
                new[] { "Transfer_A", "AirPurge_1", "Pip_1_Asp_100_in_Lqd_Z_1_A1", "Coat_1", "Coat_1_fn" },
                model.Transitions.Select(t => t.Event).ToArray());
        }

        [TestMethod]
        public void ParseSchedulingModel_KeepsTimeEventsWhenTransferContainsOnlyTime()
        {
            var service = new SchedulerFileService();
            var content = """
%  Init/Marked:   1/1
<Alphabet>
Transfer_A Transfer_A_fn Coat_1
</Alphabet>
<TransRel>
1 Transfer_A 2
2 Time_1_second 3
3 Time_1_second 4
4 Transfer_A_fn 5
5 Coat_1 6
6 Coat_1_fn 7
</TransRel>
""";

            var model = InvokeParseSchedulingModel(service, content);

            CollectionAssert.AreEqual(
                new[] { "Transfer_A", "Time_1_second", "Time_1_second", "Coat_1", "Coat_1_fn" },
                model.Transitions.Select(t => t.Event).ToArray());
        }

        [TestMethod]
        public void ParseSchedulingModel_KeepsTimeEventsWhenDropTipsContainsOnlyTime()
        {
            var service = new SchedulerFileService();
            var content = """
%  Init/Marked:   1/1
<Alphabet>
Drop_tips Drop_tips_fn Coat_1
</Alphabet>
<TransRel>
1 Drop_tips 2
2 Time_1_second 3
3 Time_1_second 4
4 Drop_tips_fn 5
5 Coat_1 6
6 Coat_1_fn 7
</TransRel>
""";

            var model = InvokeParseSchedulingModel(service, content);

            CollectionAssert.AreEqual(
                new[] { "Drop_tips", "Time_1_second", "Time_1_second", "Coat_1", "Coat_1_fn" },
                model.Transitions.Select(t => t.Event).ToArray());
        }

        [TestMethod]
        public void ParseSchedulingModel_SkipsTimeEventsWhenDropTipsContainsEffectiveEvents()
        {
            var service = new SchedulerFileService();
            var content = """
%  Init/Marked:   1/1
<Alphabet>
Drop_tips Drop_tips_fn AirPurge_1 Coat_1
</Alphabet>
<TransRel>
1 Drop_tips 2
2 Time_1_second 3
3 AirPurge_1 4
4 Time_1_second 5
5 Drop_tips_fn 6
6 Coat_1 7
7 Coat_1_fn 8
</TransRel>
""";

            var model = InvokeParseSchedulingModel(service, content);

            CollectionAssert.AreEqual(
                new[] { "Drop_tips", "AirPurge_1", "Coat_1", "Coat_1_fn" },
                model.Transitions.Select(t => t.Event).ToArray());
        }

        [TestMethod]
        public void ParseSchedulingModel_KeepsMatchingTransferCarrierFnForNestedTransferWait()
        {
            var service = new SchedulerFileService();
            var content = """
%  Init/Marked:   1/1
<Alphabet>
AirPurge_1 Transfer_Carrier_from_Prep_Z_1_L_3_P_nil_to_Wait_Z_2_L_1_P_nil AirPurge_1_fn Pip_1_Asp_100_in_Lqd_Z_1_A1 Transfer_Carrier_from_Prep_Z_1_L_3_P_nil_to_Wait_Z_2_L_1_P_nil_fn
</Alphabet>
<TransRel>
1 AirPurge_1 2
2 Transfer_Carrier_from_Prep_Z_1_L_3_P_nil_to_Wait_Z_2_L_1_P_nil 3
3 Time_1_second 4
4 Time_1_second 5
5 AirPurge_1_fn 6
6 Pip_1_Asp_100_in_Lqd_Z_1_A1 7
7 Transfer_Carrier_from_Prep_Z_1_L_3_P_nil_to_Wait_Z_2_L_1_P_nil_fn 8
</TransRel>
""";

            var model = InvokeParseSchedulingModel(service, content);

            CollectionAssert.AreEqual(
                new[]
                {
                    "AirPurge_1",
                    "Transfer_Carrier_from_Prep_Z_1_L_3_P_nil_to_Wait_Z_2_L_1_P_nil",
                    "Pip_1_Asp_100_in_Lqd_Z_1_A1",
                    "Transfer_Carrier_from_Prep_Z_1_L_3_P_nil_to_Wait_Z_2_L_1_P_nil_fn"
                },
                model.Transitions.Select(t => t.Event).ToArray());
        }

        [TestMethod]
        public void ParseSchedulingModel_DoesNotKeepTransferCarrierFnWhenTransferIsNotNested()
        {
            var service = new SchedulerFileService();
            var content = """
%  Init/Marked:   1/1
<Alphabet>
Transfer_Carrier_from_Prep_Z_1_L_3_P_nil_to_Wait_Z_2_L_1_P_nil Transfer_Carrier_from_Prep_Z_1_L_3_P_nil_to_Wait_Z_2_L_1_P_nil_fn Pip_1_Asp_100_in_Lqd_Z_1_A1
</Alphabet>
<TransRel>
1 Transfer_Carrier_from_Prep_Z_1_L_3_P_nil_to_Wait_Z_2_L_1_P_nil 2
2 Time_1_second 3
3 Transfer_Carrier_from_Prep_Z_1_L_3_P_nil_to_Wait_Z_2_L_1_P_nil_fn 4
4 Pip_1_Asp_100_in_Lqd_Z_1_A1 5
</TransRel>
""";

            var model = InvokeParseSchedulingModel(service, content);

            CollectionAssert.AreEqual(
                new[]
                {
                    "Transfer_Carrier_from_Prep_Z_1_L_3_P_nil_to_Wait_Z_2_L_1_P_nil",
                    "Time_1_second",
                    "Pip_1_Asp_100_in_Lqd_Z_1_A1"
                },
                model.Transitions.Select(t => t.Event).ToArray());
        }

        [TestMethod]
        public void ParseSchedulingModel_DoesNotKeepTransferCarrierFnWhenTransferIsDirectlyInsideCoat()
        {
            var service = new SchedulerFileService();
            var content = """
%  Init/Marked:   1/1
<Alphabet>
Coat_1 Transfer_Carrier_from_Prep_Z_1_L_3_P_nil_to_Wait_Z_2_L_1_P_nil Transfer_Carrier_from_Prep_Z_1_L_3_P_nil_to_Wait_Z_2_L_1_P_nil_fn Coat_1_fn Pip_1_Asp_100_in_Lqd_Z_1_A1
</Alphabet>
<TransRel>
1 Coat_1 2
2 Transfer_Carrier_from_Prep_Z_1_L_3_P_nil_to_Wait_Z_2_L_1_P_nil 3
3 Time_1_second 4
4 Transfer_Carrier_from_Prep_Z_1_L_3_P_nil_to_Wait_Z_2_L_1_P_nil_fn 5
5 Coat_1_fn 6
6 Pip_1_Asp_100_in_Lqd_Z_1_A1 7
</TransRel>
""";

            var model = InvokeParseSchedulingModel(service, content);

            CollectionAssert.AreEqual(
                new[]
                {
                    "Coat_1",
                    "Transfer_Carrier_from_Prep_Z_1_L_3_P_nil_to_Wait_Z_2_L_1_P_nil",
                    "Time_1_second",
                    "Coat_1_fn",
                    "Pip_1_Asp_100_in_Lqd_Z_1_A1"
                },
                model.Transitions.Select(t => t.Event).ToArray());
        }

        [TestMethod]
        public void ParseSchedulingModel_KeepsTransferCarrierFnWhenTransferIsInsideAirPurgeWithinCoat()
        {
            var service = new SchedulerFileService();
            var content = """
%  Init/Marked:   1/1
<Alphabet>
Coat_1 AirPurge_1 Transfer_Carrier_from_Prep_Z_1_L_3_P_nil_to_Wait_Z_2_L_1_P_nil AirPurge_1_fn Pip_1_Asp_100_in_Lqd_Z_1_A1 Transfer_Carrier_from_Prep_Z_1_L_3_P_nil_to_Wait_Z_2_L_1_P_nil_fn Coat_1_fn
</Alphabet>
<TransRel>
1 Coat_1 2
2 AirPurge_1 3
3 Transfer_Carrier_from_Prep_Z_1_L_3_P_nil_to_Wait_Z_2_L_1_P_nil 4
4 Time_1_second 5
5 AirPurge_1_fn 6
6 Pip_1_Asp_100_in_Lqd_Z_1_A1 7
7 Transfer_Carrier_from_Prep_Z_1_L_3_P_nil_to_Wait_Z_2_L_1_P_nil_fn 8
8 Coat_1_fn 9
</TransRel>
""";

            var model = InvokeParseSchedulingModel(service, content);

            CollectionAssert.AreEqual(
                new[]
                {
                    "Coat_1",
                    "AirPurge_1",
                    "Transfer_Carrier_from_Prep_Z_1_L_3_P_nil_to_Wait_Z_2_L_1_P_nil",
                    "Time_1_second",
                    "Pip_1_Asp_100_in_Lqd_Z_1_A1",
                    "Transfer_Carrier_from_Prep_Z_1_L_3_P_nil_to_Wait_Z_2_L_1_P_nil_fn",
                    "Coat_1_fn"
                },
                model.Transitions.Select(t => t.Event).ToArray());
        }

        [TestMethod]
        public void ParseSchedulingModel_KeepsGetTipsFnForNestedPipsAsyncEvent()
        {
            var service = new SchedulerFileService();
            var content = """
%  Init/Marked:   1/1
<Alphabet>
AirPurge_1 Pips_1_to_2_Get_200_ul_tips Get_tips_fn AirPurge_1_fn Pip_1_Asp_100_in_Lqd_Z_1_A1
</Alphabet>
<TransRel>
1 AirPurge_1 2
2 Pips_1_to_2_Get_200_ul_tips 3
3 Time_1_second 4
4 Get_tips_fn 5
5 AirPurge_1_fn 6
6 Pip_1_Asp_100_in_Lqd_Z_1_A1 7
</TransRel>
""";

            var model = InvokeParseSchedulingModel(service, content);

            CollectionAssert.AreEqual(
                new[]
                {
                    "AirPurge_1",
                    "Pips_1_to_2_Get_200_ul_tips",
                    "Time_1_second",
                    "Get_tips_fn",
                    "Pip_1_Asp_100_in_Lqd_Z_1_A1"
                },
                model.Transitions.Select(t => t.Event).ToArray());
        }

        [TestMethod]
        public void ParseSchedulingModel_KeepsGetTipsFnWhenNestedInsideTransferGlass()
        {
            var service = new SchedulerFileService();
            var content = """
%  Init/Marked:   1/1
<Alphabet>
Transfer_Glass_from_Wait_Z_1_L_1_P_1_to_Coat_Z_1_L_nil_P_1 Pips_1_to_2_Get_200_ul_tips Get_tips_fn Transfer_Glass_from_Wait_Z_1_L_1_P_1_to_Coat_Z_1_L_nil_P_1_fn AirPurge_1
</Alphabet>
<TransRel>
1 Transfer_Glass_from_Wait_Z_1_L_1_P_1_to_Coat_Z_1_L_nil_P_1 2
2 Time_1_second 3
3 Time_1_second 4
4 Time_1_second 5
5 Pips_1_to_2_Get_200_ul_tips 6
6 Time_1_second 7
7 Time_1_second 8
8 Time_1_second 9
9 Time_1_second 10
10 Time_1_second 11
11 Time_1_second 12
12 Time_1_second 13
13 Get_tips_fn 14
14 Transfer_Glass_from_Wait_Z_1_L_1_P_1_to_Coat_Z_1_L_nil_P_1_fn 15
15 AirPurge_1 16
</TransRel>
""";

            var model = InvokeParseSchedulingModel(service, content);

            CollectionAssert.AreEqual(
                new[]
                {
                    "Transfer_Glass_from_Wait_Z_1_L_1_P_1_to_Coat_Z_1_L_nil_P_1",
                    "Pips_1_to_2_Get_200_ul_tips",
                    "Get_tips_fn",
                    "AirPurge_1"
                },
                model.Transitions.Select(t => t.Event).ToArray());
        }

        [TestMethod]
        public void ParseSchedulingModel_KeepsLiquidAspFnForNestedAspAsyncEvent()
        {
            var service = new SchedulerFileService();
            var content = """
%  Init/Marked:   1/1
<Alphabet>
AirPurge_1 Pip_1_Asp_100_in_Lqd_Z_1_A1 Liquid_Asp_fn AirPurge_1_fn Film_1
</Alphabet>
<TransRel>
1 AirPurge_1 2
2 Pip_1_Asp_100_in_Lqd_Z_1_A1 3
3 Time_1_second 4
4 Liquid_Asp_fn 5
5 AirPurge_1_fn 6
6 Film_1 7
</TransRel>
""";

            var model = InvokeParseSchedulingModel(service, content);

            CollectionAssert.AreEqual(
                new[]
                {
                    "AirPurge_1",
                    "Pip_1_Asp_100_in_Lqd_Z_1_A1",
                    "Time_1_second",
                    "Liquid_Asp_fn",
                    "Film_1"
                },
                model.Transitions.Select(t => t.Event).ToArray());
        }

        [TestMethod]
        public void ParseSchedulingModel_KeepsDispSelfFnForNestedDispAsyncEvent()
        {
            var service = new SchedulerFileService();
            var content = """
%  Init/Marked:   1/1
<Alphabet>
AirPurge_1 Pip_1_Disp_100_in_Coat_Z_1_L_nil_P_1 Pip_1_Disp_100_in_Coat_Z_1_L_nil_P_1_fn AirPurge_1_fn Film_1
</Alphabet>
<TransRel>
1 AirPurge_1 2
2 Pip_1_Disp_100_in_Coat_Z_1_L_nil_P_1 3
3 Time_1_second 4
4 Pip_1_Disp_100_in_Coat_Z_1_L_nil_P_1_fn 5
5 AirPurge_1_fn 6
6 Film_1 7
</TransRel>
""";

            var model = InvokeParseSchedulingModel(service, content);

            CollectionAssert.AreEqual(
                new[]
                {
                    "AirPurge_1",
                    "Pip_1_Disp_100_in_Coat_Z_1_L_nil_P_1",
                    "Time_1_second",
                    "Pip_1_Disp_100_in_Coat_Z_1_L_nil_P_1_fn",
                    "Film_1"
                },
                model.Transitions.Select(t => t.Event).ToArray());
        }

        [TestMethod]
        public void ParseSchedulingModel_KeepsTransferGlassFromVcdFnWhenNestedInsideAspScope()
        {
            var service = new SchedulerFileService();
            var content = """
%  Init/Marked:   1/1
<Alphabet>
Pip_2_Asp_120_in_Lqd_Z_2_B1 VCD_1_fn Transfer_Glass_from_VCD_Z_1_L_nil_P_1_to_Anneal_Z_1_L_1_P_1 Liquid_Asp_fn Transfer_Glass_from_VCD_Z_1_L_nil_P_1_to_Anneal_Z_1_L_1_P_1_fn Film_1
</Alphabet>
<TransRel>
1 Pip_2_Asp_120_in_Lqd_Z_2_B1 2
2 Time_1_second 3
3 VCD_1_fn 4
4 Transfer_Glass_from_VCD_Z_1_L_nil_P_1_to_Anneal_Z_1_L_1_P_1 5
5 Time_1_second 6
6 Liquid_Asp_fn 7
7 Time_1_second 8
8 Transfer_Glass_from_VCD_Z_1_L_nil_P_1_to_Anneal_Z_1_L_1_P_1_fn 9
9 Film_1 10
</TransRel>
""";

            var model = InvokeParseSchedulingModel(service, content);

            var events = model.Transitions.Select(t => t.Event).ToArray();

            CollectionAssert.Contains(events, "Transfer_Glass_from_VCD_Z_1_L_nil_P_1_to_Anneal_Z_1_L_1_P_1_fn");
            Assert.IsTrue(
                System.Array.IndexOf(events, "Transfer_Glass_from_VCD_Z_1_L_nil_P_1_to_Anneal_Z_1_L_1_P_1")
                < System.Array.IndexOf(events, "Transfer_Glass_from_VCD_Z_1_L_nil_P_1_to_Anneal_Z_1_L_1_P_1_fn"));
        }

        [TestMethod]
        public void ParseSchedulingModel_KeepsTransferGlassFnWhenNestedInsideDispScope()
        {
            var service = new SchedulerFileService();
            var content = """
%  Init/Marked:   1/1
<Alphabet>
Pip_8_Disp_100_in_Coat_Z_1_L_nil_P_1 Transfer_Glass_from_Anneal_Z_1_L_1_P_16_to_Wait_Z_2_L_1_P_8 Pip_8_Disp_100_in_Coat_Z_1_L_nil_P_1_fn Transfer_Glass_from_Anneal_Z_1_L_1_P_16_to_Wait_Z_2_L_1_P_8_fn Coat_1
</Alphabet>
<TransRel>
1 Pip_8_Disp_100_in_Coat_Z_1_L_nil_P_1 2
2 Transfer_Glass_from_Anneal_Z_1_L_1_P_16_to_Wait_Z_2_L_1_P_8 3
3 Time_1_second 4
4 Pip_8_Disp_100_in_Coat_Z_1_L_nil_P_1_fn 5
5 Coat_1 6
6 Transfer_Glass_from_Anneal_Z_1_L_1_P_16_to_Wait_Z_2_L_1_P_8_fn 7
</TransRel>
""";

            var model = InvokeParseSchedulingModel(service, content);
            var events = model.Transitions.Select(t => t.Event).ToArray();

            CollectionAssert.Contains(events, "Transfer_Glass_from_Anneal_Z_1_L_1_P_16_to_Wait_Z_2_L_1_P_8_fn");
        }

        [DataTestMethod]
        [DataRow("Drop_tips", "Drop_tips_fn", false)]
        [DataRow("Drop_tips", "Drop_tips_fn", true)]
        [DataRow("Pip_1_Asp_100_in_Lqd_Z_1_A1", "Liquid_Asp_fn", false)]
        [DataRow("Pip_1_Asp_100_in_Lqd_Z_1_A1", "Liquid_Asp_fn", true)]
        [DataRow("Pip_1_Disp_100_in_Coat_Z_1_L_nil_P_1", "Pip_1_Disp_100_in_Coat_Z_1_L_nil_P_1_fn", false)]
        [DataRow("Pip_1_Disp_100_in_Coat_Z_1_L_nil_P_1", "Pip_1_Disp_100_in_Coat_Z_1_L_nil_P_1_fn", true)]
        public void ParseSchedulingModel_PreservesCoatInsideNestedOperationInVcd(string operation, string completion, bool coatEndsInside)
        {
            var innerEvents = coatEndsInside
                ? new[] { operation, "Coat_1", "Time_1_second", "Coat_1_fn", completion }
                : new[] { operation, "Coat_1", "Time_1_second", completion, "Coat_1_fn" };
            var originalEvents = new[] { "VCD_1" }.Concat(innerEvents).Append("VCD_1_fn").ToArray();
            var content = "<TransRel>\n" + string.Join("\n", originalEvents.Select((e, i) => $"{i + 1} {e} {i + 2}")) + "\n</TransRel>";

            var model = InvokeParseSchedulingModel(new SchedulerFileService(), content);
            var events = model.Transitions.Select(x => x.Event).ToArray();

            CollectionAssert.AreEqual(
                new[] { "VCD_1", "Coat_1", "Coat_1_fn", "VCD_1_fn" },
                events.Where(x => x == "Coat_1" || x == "Coat_1_fn" || x == "VCD_1" || x == "VCD_1_fn").ToArray());
            Assert.IsTrue(Array.IndexOf(events, operation) < Array.IndexOf(events, "Coat_1"));
            if (operation == "Drop_tips")
            {
                Assert.IsFalse(events.Any(x => x.Contains("Time_1_second") || x.StartsWith("WaitTime_")));
            }
        }

        [DataTestMethod]
        [DataRow("Pip_1_Asp_100_in_Lqd_Z_1_A1", "Liquid_Asp_fn")]
        [DataRow("Pip_1_Disp_100_in_Coat_Z_1_L_nil_P_1", "Pip_1_Disp_100_in_Coat_Z_1_L_nil_P_1_fn")]
        public void ParseSchedulingModel_DoesNotScanBeyondVcdEndForNestedOperation(string operation, string completion)
        {
            var content = $"<TransRel>\n1 VCD_1 2\n2 {operation} 3\n3 VCD_1_fn 4\n4 Anneal_in_Anneal_Z_1_L_1_P_1 5\n5 {completion} 6\n</TransRel>";

            var model = InvokeParseSchedulingModel(new SchedulerFileService(), content);
            var events = model.Transitions.Select(x => x.Event).ToArray();

            Assert.AreEqual(1, events.Count(x => x == "Anneal_in_Anneal_Z_1_L_1_P_1"));
            Assert.IsTrue(Array.IndexOf(events, "VCD_1_fn") < Array.IndexOf(events, "Anneal_in_Anneal_Z_1_L_1_P_1"));
        }

        [TestMethod]
        public void ParseSchedulingModel_PreservesCoatCompletionInsideDropInVcd()
        {
            var content = "<TransRel>\n1 VCD_1 2\n2 Coat_1 3\n3 Drop_tips 4\n4 Coat_1_fn 5\n5 Drop_tips_fn 6\n6 VCD_1_fn 7\n</TransRel>";

            var model = InvokeParseSchedulingModel(new SchedulerFileService(), content);

            CollectionAssert.AreEqual(
                new[] { "VCD_1", "Coat_1", "Drop_tips", "Coat_1_fn", "VCD_1_fn" },
                model.Transitions.Select(x => x.Event).ToArray());
        }

        [TestMethod]
        public void ParseSchedulingModel_DoesNotTreatDropCompletionAsNestedStart()
        {
            var service = new SchedulerFileService();
            var method = typeof(SchedulerFileService).GetMethod("TryAddCoatNestedScopedEvent", BindingFlags.Instance | BindingFlags.NonPublic)!;
            var model = new SchedulingModel { Transitions = new List<StateTransition>() };
            var args = new object?[] { new[] { "1 Drop_tips_fn 2" }, 0, 1, 0, 0, model, "Drop_tips_fn", null };

            Assert.IsFalse((bool)method.Invoke(service, args)!);
            Assert.AreEqual(0, model.Transitions.Count);
        }

        [TestMethod]
        public void ParseSchedulingModel_DoesNotPromoteDropInternalTimeToWaitInsideCoatScope()
        {
            var service = new SchedulerFileService();
            var content = """
%  Init/Marked:   1/1
<Alphabet>
Coat_1 Transfer_Glass_from_VCD_Z_1_L_nil_P_1_to_Anneal_Z_1_L_1_P_1 Drop_tips Drop_tips_fn Coat_1_fn Anneal_in_Anneal_Z_1_L_1_P_1
</Alphabet>
<TransRel>
132 Coat_1 133
133 Transfer_Glass_from_VCD_Z_1_L_nil_P_1_to_Anneal_Z_1_L_1_P_1 134
134 Drop_tips 135
135 Time_1_second 136
136 Time_1_second 137
137 Time_1_second 138
138 Time_1_second 139
139 Time_1_second 140
140 Time_1_second 141
141 Time_1_second 142
142 Drop_tips_fn 143
143 Time_1_second 144
144 Time_1_second 145
145 Time_1_second 146
146 Coat_1_fn 147
147 Anneal_in_Anneal_Z_1_L_1_P_1 148
</TransRel>
""";

            var model = InvokeParseSchedulingModel(service, content);
            var events = model.Transitions.Select(t => t.Event).ToArray();

            CollectionAssert.Contains(events, "Drop_tips");
            CollectionAssert.DoesNotContain(events, "WaitTime_7");
            Assert.IsTrue(events.All(e => !e.StartsWith("WaitTime_", StringComparison.OrdinalIgnoreCase)));
        }

        [TestMethod]
        public void ParseSchedulingModel_KeepsAirPurgeScopeAroundEffectiveEvents()
        {
            var service = new SchedulerFileService();
            var content = """
%  Init/Marked:   1/1
<Alphabet>
AirPurge_2 Anneal_in_Anneal_Z_1_L_1_P_1_fn Transfer_Glass_from_Anneal_Z_1_L_1_P_1_to_Wait_Z_1_L_1_P_1 AirPurge_2_fn
</Alphabet>
<TransRel>
911 AirPurge_2 912
912 Time_1_second 913
913 Time_1_second 914
914 Time_1_second 915
915 Time_1_second 916
916 Anneal_in_Anneal_Z_1_L_1_P_1_fn 917
917 Transfer_Glass_from_Anneal_Z_1_L_1_P_1_to_Wait_Z_1_L_1_P_1 918
918 Time_1_second 919
919 AirPurge_2_fn 920
</TransRel>
""";

            var model = InvokeParseSchedulingModel(service, content);

            CollectionAssert.AreEqual(
                new[]
                {
                    "AirPurge_2",
                    "Anneal_in_Anneal_Z_1_L_1_P_1_fn",
                    "Transfer_Glass_from_Anneal_Z_1_L_1_P_1_to_Wait_Z_1_L_1_P_1",
                    "AirPurge_2_fn"
                },
                model.Transitions.Select(t => t.Event).ToArray());
        }

        [TestMethod]
        public void ParseSchedulingModel_KeepsAirPurgeScopeForProvidedWftTranPath()
        {
            var service = new SchedulerFileService();
            var content = """
%  Init/Marked:   1/1
<Alphabet>
Transfer_Glass_from_Wait_Z_1_L_1_P_6_to_Coat_Z_1_L_nil_P_1 Transfer_Glass_from_Wait_Z_1_L_1_P_6_to_Coat_Z_1_L_nil_P_1_fn AirPurge_1 Anneal_in_Anneal_Z_1_L_1_P_1_fn Transfer_Glass_from_Anneal_Z_1_L_1_P_1_to_Wait_Z_1_L_1_P_1 AirPurge_1_fn Pip_6_Asp_100_in_Lqd_Z_1_F1 Transfer_Glass_from_Anneal_Z_1_L_1_P_1_to_Wait_Z_1_L_1_P_1_fn Liquid_Asp_fn Pip_6_Disp_100_in_Coat_Z_1_L_nil_P_1 Pip_6_Disp_100_in_Coat_Z_1_L_nil_P_1_fn Coat_1
</Alphabet>
<TransRel>
436 Transfer_Glass_from_Wait_Z_1_L_1_P_6_to_Coat_Z_1_L_nil_P_1 437
437 Time_1_second 438
438 Time_1_second 439
439 Time_1_second 440
440 Time_1_second 441
441 Time_1_second 442
442 Time_1_second 443
443 Time_1_second 444
444 Time_1_second 445
445 Time_1_second 446
446 Time_1_second 447
447 Transfer_Glass_from_Wait_Z_1_L_1_P_6_to_Coat_Z_1_L_nil_P_1_fn 448
448 AirPurge_1 449
449 Time_1_second 450
450 Time_1_second 451
451 Anneal_in_Anneal_Z_1_L_1_P_1_fn 452
452 Transfer_Glass_from_Anneal_Z_1_L_1_P_1_to_Wait_Z_1_L_1_P_1 453
453 Time_1_second 454
454 Time_1_second 455
455 Time_1_second 456
456 AirPurge_1_fn 457
457 Pip_6_Asp_100_in_Lqd_Z_1_F1 458
458 Time_1_second 459
459 Time_1_second 460
460 Time_1_second 461
461 Time_1_second 462
462 Time_1_second 463
463 Transfer_Glass_from_Anneal_Z_1_L_1_P_1_to_Wait_Z_1_L_1_P_1_fn 464
464 Time_1_second 465
465 Liquid_Asp_fn 466
466 Pip_6_Disp_100_in_Coat_Z_1_L_nil_P_1 467
467 Time_1_second 468
468 Time_1_second 469
469 Time_1_second 470
470 Time_1_second 471
471 Time_1_second 472
472 Time_1_second 473
473 Pip_6_Disp_100_in_Coat_Z_1_L_nil_P_1_fn 474
474 Coat_1 475
</TransRel>
""";

            var model = InvokeParseSchedulingModel(service, content);
            var events = model.Transitions.Select(t => t.Event).ToArray();

            var airPurgeIndex = System.Array.IndexOf(events, "AirPurge_1");
            Assert.AreEqual(airPurgeIndex + 1, System.Array.IndexOf(events, "Anneal_in_Anneal_Z_1_L_1_P_1_fn"));
            Assert.AreEqual(airPurgeIndex + 2, System.Array.IndexOf(events, "Transfer_Glass_from_Anneal_Z_1_L_1_P_1_to_Wait_Z_1_L_1_P_1"));
            Assert.AreEqual(airPurgeIndex + 3, System.Array.IndexOf(events, "AirPurge_1_fn"));
        }

        [TestMethod]
        public void ParseSchedulingModel_KeepsFilmFnBetweenSequentialFilmEvents()
        {
            var service = new SchedulerFileService();
            var content = """
%  Init/Marked:   1/1
<Alphabet>
Transfer_Carrier_from_Wait_Z_2_L_1_P_nil_to_Film_Z_1_L_1_P_nil Drop_tips_fn Transfer_Carrier_from_Wait_Z_2_L_1_P_nil_to_Film_Z_1_L_1_P_nil_fn Film Film_fn
</Alphabet>
<TransRel>
2672 Transfer_Carrier_from_Wait_Z_2_L_1_P_nil_to_Film_Z_1_L_1_P_nil 2673
2673 Time_1_second 2674
2674 Time_1_second 2675
2675 Time_1_second 2676
2676 Drop_tips_fn 2677
2677 Time_1_second 2678
2678 Time_1_second 2679
2679 Time_1_second 2680
2680 Time_1_second 2681
2681 Transfer_Carrier_from_Wait_Z_2_L_1_P_nil_to_Film_Z_1_L_1_P_nil_fn 2682
2682 Film 2683
2683 Time_1_second 2684
2684 Time_1_second 2685
2685 Time_1_second 2686
2686 Time_1_second 2687
2687 Time_1_second 2688
2688 Time_1_second 2689
2689 Film_fn 2690
2690 Film 2691
2691 Time_1_second 2692
2692 Time_1_second 2693
2693 Time_1_second 2694
2694 Time_1_second 2695
2695 Time_1_second 2696
2696 Time_1_second 2697
2697 Film_fn 2698
</TransRel>
""";

            var model = InvokeParseSchedulingModel(service, content);

            var events = model.Transitions.Select(t => t.Event).ToArray();

            Assert.AreEqual(2, events.Count(x => x == "Film"));
            Assert.AreEqual(2, events.Count(x => x == "Film_fn"));
            for (int index = 0; index < events.Length - 1; index++)
            {
                Assert.IsFalse(events[index] == "Film" && events[index + 1] == "Film");
            }
        }

        [TestMethod]
        public void ExecuteSchedule_DoesNotStartAsyncFilmForSequentialFilmSeparatedByFilmFn()
        {
            var controller = new AiController(new SchedulerParameterModel());
            var scheduler = new Scheduler(new SchedulingModel
            {
                InitialState = 1,
                MarkedState = 7,
                Transitions = new List<StateTransition>
                {
                    Transition(1, "Transfer_Carrier_from_Wait_Z_2_L_1_P_nil_to_Film_Z_1_L_1_P_nil", 2),
                    Transition(2, "Drop_tips_fn", 3),
                    Transition(3, "Film", 4),
                    Transition(4, "Film_fn", 5),
                    Transition(5, "Film", 6),
                    Transition(6, "Film_fn", 7)
                }
            }, controller);

            scheduler.ExecuteSchedule(new SchedulerParameterModel());

            var treeNodes = controller.GetType()
                .GetField("nodes", BindingFlags.Instance | BindingFlags.NonPublic)!
                .GetValue(controller) as ObservableCollection<TreeNodeBase>;
            Assert.IsFalse(treeNodes!.OfType<WindowBusiness.Model.LogicCommandsModel.SubroutineModel>().Any(x => x.Name.StartsWith("Film")));
            Assert.IsFalse(treeNodes!.OfType<WindowBusiness.Model.LogicCommandsModel.SubroutineExecuteModel>().Any(x => x.TaskName.StartsWith("Film")));
        }

        [TestMethod]
        public void ExecuteSchedule_DoesNotSetWftTranForAspWithoutAnnealTransferInsideScope()
        {
            var controller = new RecordingAiController();
            var scheduler = new Scheduler(new SchedulingModel
            {
                InitialState = 15,
                MarkedState = 33,
                Transitions = new List<StateTransition>
                {
                    Transition(15, "AirPurge_1", 16),
                    Transition(16, "Time_1_second", 17),
                    Transition(17, "AirPurge_1_fn", 18),
                    Transition(18, "Pip_1_Asp_100_in_Lqd_Z_1_A1", 19),
                    Transition(19, "Time_1_second", 20),
                    Transition(20, "Liquid_Asp_fn", 21),
                    Transition(21, "Pip_1_Disp_100_in_Coat_Z_1_L_nil_P_1", 22),
                    Transition(22, "Anneal_in_Anneal_Z_1_L_1_P_1_fn", 23),
                    Transition(23, "Transfer_Glass_from_Anneal_Z_1_L_1_P_1_to_Wait_Z_2_L_1_P_1", 24),
                    Transition(24, "Pip_1_Disp_100_in_Coat_Z_1_L_nil_P_1_fn", 25),
                    Transition(25, "Transfer_Glass_from_Anneal_Z_1_L_1_P_1_to_Wait_Z_2_L_1_P_1_fn", 26),
                    Transition(26, "Coat_1", 27),
                    Transition(27, "Coat_1_fn", 33)
                }
            }, controller);

            scheduler.ExecuteSchedule(new SchedulerParameterModel());

            var aspRecord = controller.WftContextRecords.Single(x => x.Event == "Pip_1_Asp_100_in_Lqd_Z_1_A1");
            Assert.IsNull(aspRecord.AnnealTransition);
            Assert.IsNull(aspRecord.TransferTransition);
        }

        [TestMethod]
        public void ExecuteSchedule_SetsWftTranForDispWhenAnnealFnAndTransferWithinFiveTransitions()
        {
            var controller = new RecordingAiController();
            var scheduler = new Scheduler(new SchedulingModel
            {
                InitialState = 2649,
                MarkedState = 2672,
                Transitions = new List<StateTransition>
                {
                    Transition(2649, "Pip_8_Asp_100_in_Lqd_Z_1_H3", 2650),
                    Transition(2650, "Time_1_second", 2651),
                    Transition(2651, "Liquid_Asp_fn", 2652),
                    Transition(2652, "Pip_8_Disp_100_in_Coat_Z_1_L_nil_P_1", 2653),
                    Transition(2653, "Anneal_in_Anneal_Z_1_L_1_P_16_fn", 2654),
                    Transition(2654, "Transfer_Glass_from_Anneal_Z_1_L_1_P_16_to_Wait_Z_2_L_1_P_8", 2655),
                    Transition(2655, "Time_1_second", 2656),
                    Transition(2656, "Pip_8_Disp_100_in_Coat_Z_1_L_nil_P_1_fn", 2657),
                    Transition(2657, "Coat_1", 2658),
                    Transition(2658, "Drop_tips", 2659),
                    Transition(2659, "Transfer_Glass_from_Anneal_Z_1_L_1_P_16_to_Wait_Z_2_L_1_P_8_fn", 2672)
                },
                WftTranPlans = new List<WftTranPlan>
                {
                    new()
                    {
                        AnchorTransitionState = 2652,
                        AnnealFnTransitionState = 2653,
                        TransferTransitionState = 2654,
                        TransferFnTransitionState = 2659,
                        AnchorEvent = "Pip_8_Disp_100_in_Coat_Z_1_L_nil_P_1",
                        AnnealFnEvent = "Anneal_in_Anneal_Z_1_L_1_P_16_fn",
                        TransferEvent = "Transfer_Glass_from_Anneal_Z_1_L_1_P_16_to_Wait_Z_2_L_1_P_8",
                        TransferFnEvent = "Transfer_Glass_from_Anneal_Z_1_L_1_P_16_to_Wait_Z_2_L_1_P_8_fn"
                    }
                }
            }, controller);

            scheduler.ExecuteSchedule(new SchedulerParameterModel());

            var dispRecord = controller.WftContextRecords.Single(x => x.Event == "Pip_8_Disp_100_in_Coat_Z_1_L_nil_P_1");
            Assert.IsNotNull(dispRecord.AnnealTransition);
            Assert.IsNotNull(dispRecord.TransferTransition);
            Assert.AreEqual("Anneal_in_Anneal_Z_1_L_1_P_16_fn", dispRecord.AnnealTransition!.Event);
            Assert.AreEqual("Transfer_Glass_from_Anneal_Z_1_L_1_P_16_to_Wait_Z_2_L_1_P_8", dispRecord.TransferTransition!.Event);
        }

        [DataTestMethod]
        [DataRow(false, false)]
        [DataRow(true, false)]
        [DataRow(false, true)]
        public void ExecuteSchedule_DoesNotEmitMainAnnealWaitWhenLaterWftTranPlanOwnsCompletion(bool parseGen, bool asyncPredecessor)
        {
            var transferEvent = "Transfer_Glass_from_Anneal_Z_1_L_1_P_4_to_Anneal_Z_2_L_1_P_4";
            var annealFnEvent = "Anneal_in_Anneal_Z_1_L_1_P_4_fn";
            var controller = new AiController(new SchedulerParameterModel());
            var model = new SchedulingModel
            {
                InitialState = 1,
                MarkedState = 8,
                Transitions = new List<StateTransition>
                {
                    new() { CurrentState = 1, OriginalState = 2899, Event = annealFnEvent, NextState = 2 },
                    new() { CurrentState = 2, OriginalState = 2900, Event = "Transfer_Glass_from_Wait_Z_3_L_1_P_6_to_Coat_Z_1_L_nil_P_1_fn", NextState = 3 },
                    new() { CurrentState = 3, OriginalState = 2901, Event = "AirPurge_1", NextState = 4 },
                    new() { CurrentState = 4, OriginalState = 2902, Event = transferEvent, NextState = 5 },
                    new() { CurrentState = 5, OriginalState = 2912, Event = "AirPurge_1_fn", NextState = 6 },
                    new() { CurrentState = 6, OriginalState = 2913, Event = "Pip_6_Asp_110_in_Lqd_Z_2_A4", NextState = 7 },
                    new() { CurrentState = 7, OriginalState = 2919, Event = transferEvent + "_fn", NextState = 8 }
                },
                WftTranPlans = new List<WftTranPlan>
                {
                    new()
                    {
                        AnchorTransitionState = 3,
                        AnnealFnTransitionState = 1,
                        TransferTransitionState = 4,
                        AnchorOriginalState = 2901,
                        AnnealFnOriginalState = 2899,
                        TransferOriginalState = 2902,
                        AnchorEvent = "AirPurge_1",
                        AnnealFnEvent = annealFnEvent,
                        TransferEvent = transferEvent,
                        TransferFnEvent = transferEvent + "_fn"
                    }
                }
            };

            if (parseGen)
            {
                model = InvokeParseSchedulingModel(new SchedulerFileService(), """
% Init/Marked: 1/1
<TransRel>
2899 Anneal_in_Anneal_Z_1_L_1_P_4_fn 2900
2900 Transfer_Glass_from_Wait_Z_3_L_1_P_6_to_Coat_Z_1_L_nil_P_1_fn 2901
2901 AirPurge_1 2902
2902 Transfer_Glass_from_Anneal_Z_1_L_1_P_4_to_Anneal_Z_2_L_1_P_4 2903
2903 Time_1_second 2904
2904 Time_1_second 2905
2905 Time_1_second 2906
2906 Time_1_second 2907
2907 Time_1_second 2908
2908 Time_1_second 2909
2909 Time_1_second 2910
2910 Time_1_second 2911
2911 Time_1_second 2912
2912 AirPurge_1_fn 2913
2913 Pip_6_Asp_110_in_Lqd_Z_2_A4 2914
2914 Time_1_second 2919
2919 Transfer_Glass_from_Anneal_Z_1_L_1_P_4_to_Anneal_Z_2_L_1_P_4_fn 2920
2920 Liquid_Asp_fn 2921
</TransRel>
""");
                var plan = model.WftTranPlans.Single(x => x.AnchorOriginalState == 2901);
                Assert.AreEqual(2899, plan.AnnealFnOriginalState);
                Assert.AreEqual(2902, plan.TransferOriginalState);
                Assert.IsTrue(plan.AnnealFnTransitionState < plan.AnchorTransitionState);
            }

            if (asyncPredecessor)
            {
                model.Transitions[1].Event = "Drop_tips";
            }

            var nodes = new Scheduler(model, controller).ExecuteSchedule(new SchedulerParameterModel()).ToList();
            var wftTran = nodes.OfType<WindowBusiness.Model.LogicCommandsModel.SubroutineModel>()
                .Single(x => x.Name == "WftTran100");

            Assert.AreEqual(0, nodes.OfType<WindowBusiness.Model.LogicCommandsModel.WaitForTimerModel>()
                .Count(x => x.TimerId == "4"));
            Assert.AreEqual(1, wftTran.Children.OfType<WindowBusiness.Model.LogicCommandsModel.WaitForTimerModel>()
                .Count(x => x.TimerId == "4"));
            Assert.AreEqual(1, nodes.OfType<WindowBusiness.Model.LogicCommandsModel.SubroutineExecuteModel>()
                .Count(x => x.TaskName == "WftTran100" && x.SubroutineType == AE.MatX.Model.Enums.SubroutineType.Running));
            Assert.AreEqual(1, wftTran.Children.OfType<WindowBusiness.Model.GRACommandsModel.TransferModel>()
                .Count(x => x.PickUpPosition == "HeatStage1" && x.PickUpPoint == "4"));
        }

        [TestMethod]
        public void ExecuteSchedule_SetsWftTranForAirPurgeWhenAnnealFnAndTransferWithinFiveTransitions()
        {
            var controller = new RecordingAiController();
            var scheduler = new Scheduler(new SchedulingModel
            {
                InitialState = 436,
                MarkedState = 474,
                Transitions = new List<StateTransition>
                {
                    Transition(436, "Transfer_Glass_from_Wait_Z_1_L_1_P_6_to_Coat_Z_1_L_nil_P_1", 437),
                    Transition(437, "Time_1_second", 448),
                    Transition(448, "AirPurge_1", 449),
                    Transition(449, "Time_1_second", 451),
                    Transition(451, "Anneal_in_Anneal_Z_1_L_1_P_1_fn", 452),
                    Transition(452, "Transfer_Glass_from_Anneal_Z_1_L_1_P_1_to_Wait_Z_1_L_1_P_1", 453),
                    Transition(453, "Time_1_second", 456),
                    Transition(456, "AirPurge_1_fn", 457),
                    Transition(457, "Pip_6_Asp_100_in_Lqd_Z_1_F1", 458),
                    Transition(458, "Transfer_Glass_from_Anneal_Z_1_L_1_P_1_to_Wait_Z_1_L_1_P_1_fn", 465),
                    Transition(465, "Liquid_Asp_fn", 466),
                    Transition(466, "Pip_6_Disp_100_in_Coat_Z_1_L_nil_P_1", 467),
                    Transition(467, "Pip_6_Disp_100_in_Coat_Z_1_L_nil_P_1_fn", 474)
                },
                WftTranPlans = new List<WftTranPlan>
                {
                    new()
                    {
                        AnchorTransitionState = 448,
                        AnnealFnTransitionState = 451,
                        TransferTransitionState = 452,
                        TransferFnTransitionState = 458,
                        AnchorEvent = "AirPurge_1",
                        AnnealFnEvent = "Anneal_in_Anneal_Z_1_L_1_P_1_fn",
                        TransferEvent = "Transfer_Glass_from_Anneal_Z_1_L_1_P_1_to_Wait_Z_1_L_1_P_1",
                        TransferFnEvent = "Transfer_Glass_from_Anneal_Z_1_L_1_P_1_to_Wait_Z_1_L_1_P_1_fn"
                    }
                }
            }, controller);

            scheduler.ExecuteSchedule(new SchedulerParameterModel());

            var airPurgeRecord = controller.WftContextRecords.Single(x => x.Event == "AirPurge_1");
            Assert.IsNotNull(airPurgeRecord.AnnealTransition);
            Assert.IsNotNull(airPurgeRecord.TransferTransition);
            Assert.AreEqual("Anneal_in_Anneal_Z_1_L_1_P_1_fn", airPurgeRecord.AnnealTransition!.Event);
            Assert.AreEqual("Transfer_Glass_from_Anneal_Z_1_L_1_P_1_to_Wait_Z_1_L_1_P_1", airPurgeRecord.TransferTransition!.Event);
        }

        [TestMethod]
        public void ParseSchedulingModel_BindsVcdTransAcrossTransferGlassFnInZeroTimeWindow()
        {
            var service = new SchedulerFileService();
            var content = """
%  Init/Marked:   1/1
<Alphabet>
Pip_3_Disp_120_in_Coat_Z_1_L_nil_P_1 VCD_2_fn Transfer_Glass_from_Anneal_Z_1_L_1_P_6_to_Wait_Z_1_L_1_P_6_fn Transfer_Glass_from_VCD_Z_2_L_nil_P_1_to_Anneal_Z_1_L_1_P_10 Pip_3_Disp_120_in_Coat_Z_1_L_nil_P_1_fn Transfer_Glass_from_VCD_Z_2_L_nil_P_1_to_Anneal_Z_1_L_1_P_10_fn
</Alphabet>
<TransRel>
1060 Pip_3_Disp_120_in_Coat_Z_1_L_nil_P_1 1061
1061 Time_1_second 1062
1062 VCD_2_fn 1063
1063 Transfer_Glass_from_Anneal_Z_1_L_1_P_6_to_Wait_Z_1_L_1_P_6_fn 1064
1064 Transfer_Glass_from_VCD_Z_2_L_nil_P_1_to_Anneal_Z_1_L_1_P_10 1065
1065 Time_1_second 1066
1066 Pip_3_Disp_120_in_Coat_Z_1_L_nil_P_1_fn 1067
1067 Transfer_Glass_from_VCD_Z_2_L_nil_P_1_to_Anneal_Z_1_L_1_P_10_fn 1068
</TransRel>
""";

            var model = InvokeParseSchedulingModel(service, content);

            var plan = model.VcdTransPlans.Single(x => x.AnchorEvent == "Pip_3_Disp_120_in_Coat_Z_1_L_nil_P_1");
            Assert.AreEqual("VCD_2_fn", plan.VcdFnEvent);
            Assert.AreEqual("Transfer_Glass_from_VCD_Z_2_L_nil_P_1_to_Anneal_Z_1_L_1_P_10", plan.TransferEvent);
            Assert.AreEqual("Transfer_Glass_from_VCD_Z_2_L_nil_P_1_to_Anneal_Z_1_L_1_P_10_fn", plan.TransferFnEvent);
            Assert.IsTrue(plan.VcdFnTransitionState > 0);
            Assert.IsTrue(plan.TransferTransitionState > 0);
            Assert.IsTrue(plan.TransferFnTransitionState > 0);
        }

        [TestMethod]
        public void ParseSchedulingModel_DoesNotBindWftTranInsideDispScopeWithoutTransferFn()
        {
            var service = new SchedulerFileService();
            var content = """
%  Init/Marked:   1/1
<Alphabet>
VCD_2 Pip_1_Disp_116_in_Coat_Z_1_L_nil_P_1 Anneal_in_Anneal_Z_1_L_1_P_1_fn Transfer_Glass_from_Anneal_Z_1_L_1_P_1_to_Wait_Z_1_L_1_P_1 Pip_1_Disp_116_in_Coat_Z_1_L_nil_P_1_fn VCD_2_fn
</Alphabet>
<TransRel>
846 VCD_2 847
847 Time_1_second 848
848 Time_1_second 849
849 Pip_1_Disp_116_in_Coat_Z_1_L_nil_P_1 850
850 Time_1_second 851
851 Time_1_second 852
852 Anneal_in_Anneal_Z_1_L_1_P_1_fn 853
853 Transfer_Glass_from_Anneal_Z_1_L_1_P_1_to_Wait_Z_1_L_1_P_1 854
854 Time_1_second 855
855 Pip_1_Disp_116_in_Coat_Z_1_L_nil_P_1_fn 856
856 VCD_2_fn 857
</TransRel>
""";

            var model = InvokeParseSchedulingModel(service, content);
            var events = model.Transitions.Select(t => t.Event).ToArray();

            CollectionAssert.Contains(events, "Pip_1_Disp_116_in_Coat_Z_1_L_nil_P_1");
            CollectionAssert.Contains(events, "Anneal_in_Anneal_Z_1_L_1_P_1_fn");
            CollectionAssert.Contains(events, "Transfer_Glass_from_Anneal_Z_1_L_1_P_1_to_Wait_Z_1_L_1_P_1");
            Assert.IsFalse(model.WftTranPlans.Any(x => x.AnchorEvent == "Pip_1_Disp_116_in_Coat_Z_1_L_nil_P_1"));
        }

        [TestMethod]
        public void ParseSchedulingModel_BindsWftTranWhenAnnealFnIsBeforeAirPurgeInZeroTimeWindow()
        {
            var service = new SchedulerFileService();
            var content = """
%  Init/Marked:   1/1
<Alphabet>
Anneal_in_Anneal_Z_1_L_1_P_9_fn Transfer_Glass_from_Wait_Z_2_L_1_P_6_to_Coat_Z_1_L_nil_P_1_fn AirPurge_1 Transfer_Glass_from_Anneal_Z_1_L_1_P_9_to_Wait_Z_2_L_1_P_1 AirPurge_1_fn Pip_6_Asp_126_in_Lqd_Z_1_F2 VCD_1_fn Transfer_Glass_from_Anneal_Z_1_L_1_P_9_to_Wait_Z_2_L_1_P_1_fn
</Alphabet>
<TransRel>
1351 Anneal_in_Anneal_Z_1_L_1_P_9_fn 1352
1352 Transfer_Glass_from_Wait_Z_2_L_1_P_6_to_Coat_Z_1_L_nil_P_1_fn 1353
1353 AirPurge_1 1354
1354 Transfer_Glass_from_Anneal_Z_1_L_1_P_9_to_Wait_Z_2_L_1_P_1 1355
1355 Time_1_second 1356
1356 AirPurge_1_fn 1357
1357 Pip_6_Asp_126_in_Lqd_Z_1_F2 1358
1358 VCD_1_fn 1359
1359 Transfer_Glass_from_Anneal_Z_1_L_1_P_9_to_Wait_Z_2_L_1_P_1_fn 1360
</TransRel>
""";

            var model = InvokeParseSchedulingModel(service, content);

            var plan = model.WftTranPlans.Single(x => x.AnchorEvent == "AirPurge_1");
            Assert.AreEqual("Anneal_in_Anneal_Z_1_L_1_P_9_fn", plan.AnnealFnEvent);
            Assert.AreEqual("Transfer_Glass_from_Anneal_Z_1_L_1_P_9_to_Wait_Z_2_L_1_P_1", plan.TransferEvent);
            Assert.IsTrue(plan.AnchorTransitionState > 0);
            Assert.IsTrue(plan.AnnealFnTransitionState > 0);
            Assert.IsTrue(plan.TransferTransitionState > 0);
            Assert.IsTrue(plan.TransferFnTransitionState > 0);
        }

        [TestMethod]
        public void ParseSchedulingModel_DoesNotBindWftTranWhenTimeBetweenAnnealFnAndAnchor()
        {
            var service = new SchedulerFileService();
            var content = """
%  Init/Marked:   1/1
<Alphabet>
Anneal_in_Anneal_Z_1_L_1_P_9_fn AirPurge_1 Transfer_Glass_from_Anneal_Z_1_L_1_P_9_to_Wait_Z_2_L_1_P_1 AirPurge_1_fn Transfer_Glass_from_Anneal_Z_1_L_1_P_9_to_Wait_Z_2_L_1_P_1_fn
</Alphabet>
<TransRel>
1351 Anneal_in_Anneal_Z_1_L_1_P_9_fn 1352
1352 Time_1_second 1353
1353 AirPurge_1 1354
1354 Transfer_Glass_from_Anneal_Z_1_L_1_P_9_to_Wait_Z_2_L_1_P_1 1355
1355 AirPurge_1_fn 1356
1356 Transfer_Glass_from_Anneal_Z_1_L_1_P_9_to_Wait_Z_2_L_1_P_1_fn 1357
</TransRel>
""";

            var model = InvokeParseSchedulingModel(service, content);

            Assert.IsFalse(model.WftTranPlans.Any(x => x.AnchorEvent == "AirPurge_1"));
        }

        [TestMethod]
        public void ParseSchedulingModel_DoesNotBindWftTranWhenStartEventBetweenAnnealFnAndAnchor()
        {
            var service = new SchedulerFileService();
            var content = """
%  Init/Marked:   1/1
<Alphabet>
Anneal_in_Anneal_Z_1_L_1_P_9_fn Transfer_Glass_from_Wait_Z_2_L_1_P_6_to_Coat_Z_1_L_nil_P_1 Transfer_Glass_from_Wait_Z_2_L_1_P_6_to_Coat_Z_1_L_nil_P_1_fn AirPurge_1 Transfer_Glass_from_Anneal_Z_1_L_1_P_9_to_Wait_Z_2_L_1_P_1 AirPurge_1_fn Transfer_Glass_from_Anneal_Z_1_L_1_P_9_to_Wait_Z_2_L_1_P_1_fn
</Alphabet>
<TransRel>
1351 Anneal_in_Anneal_Z_1_L_1_P_9_fn 1352
1352 Transfer_Glass_from_Wait_Z_2_L_1_P_6_to_Coat_Z_1_L_nil_P_1 1353
1353 Transfer_Glass_from_Wait_Z_2_L_1_P_6_to_Coat_Z_1_L_nil_P_1_fn 1354
1354 AirPurge_1 1355
1355 Transfer_Glass_from_Anneal_Z_1_L_1_P_9_to_Wait_Z_2_L_1_P_1 1356
1356 AirPurge_1_fn 1357
1357 Transfer_Glass_from_Anneal_Z_1_L_1_P_9_to_Wait_Z_2_L_1_P_1_fn 1358
</TransRel>
""";

            var model = InvokeParseSchedulingModel(service, content);

            Assert.IsFalse(model.WftTranPlans.Any(x => x.AnchorEvent == "AirPurge_1"));
        }

        [TestMethod]
        public void ExecuteSchedule_StartsAnnealTimerBeforeCoatWaitForZeroTimeVcdTransferCompletion()
        {
            var service = new SchedulerFileService();
            var content = """
%  Init/Marked:   1/1
<Alphabet>
Coat_1 Transfer_Glass_from_VCD_Z_2_L_nil_P_1_to_Anneal_Z_1_L_1_P_10 Coat_1_fn Transfer_Glass_from_VCD_Z_2_L_nil_P_1_to_Anneal_Z_1_L_1_P_10_fn Anneal_in_Anneal_Z_1_L_1_P_10
</Alphabet>
<TransRel>
1075 Coat_1 1076
1076 Transfer_Glass_from_VCD_Z_2_L_nil_P_1_to_Anneal_Z_1_L_1_P_10 1077
1077 Time_1_second 1078
1078 Coat_1_fn 1079
1079 Transfer_Glass_from_VCD_Z_2_L_nil_P_1_to_Anneal_Z_1_L_1_P_10_fn 1080
1080 Anneal_in_Anneal_Z_1_L_1_P_10 1081
</TransRel>
""";

            var model = InvokeParseSchedulingModel(service, content);
            var controller = new AiController(new SchedulerParameterModel());
            var scheduler = new Scheduler(model, controller);

            var nodes = scheduler.ExecuteSchedule(new SchedulerParameterModel()).ToList();
            var startTimerIndex = nodes.FindIndex(x => x is WindowBusiness.Model.LogicCommandsModel.StartTimerModel);
            var coatWaitIndex = nodes.FindIndex(x => x is WindowBusiness.Model.LogicCommandsModel.SubroutineExecuteModel wait
                && wait.SubroutineType == AE.MatX.Model.Enums.SubroutineType.Wait
                && wait.TaskName.StartsWith("Coat", StringComparison.OrdinalIgnoreCase));

            Assert.AreEqual(1, model.CoatAnnealTimerPlans.Count);
            Assert.IsTrue(startTimerIndex >= 0);
            Assert.IsTrue(coatWaitIndex >= 0);
            Assert.IsTrue(startTimerIndex < coatWaitIndex);
            Assert.AreEqual(1, nodes.Count(x => x is WindowBusiness.Model.LogicCommandsModel.StartTimerModel));
        }

        [TestMethod]
        public void ParseSchedulingModel_DoesNotPlanAnnealTimerBeforeCoatWaitWhenTimeSeparatesTransferFn()
        {
            var service = new SchedulerFileService();
            var content = """
%  Init/Marked:   1/1
<Alphabet>
Coat_1 Transfer_Glass_from_VCD_Z_2_L_nil_P_1_to_Anneal_Z_1_L_1_P_10 Coat_1_fn Transfer_Glass_from_VCD_Z_2_L_nil_P_1_to_Anneal_Z_1_L_1_P_10_fn Anneal_in_Anneal_Z_1_L_1_P_10
</Alphabet>
<TransRel>
1075 Coat_1 1076
1076 Transfer_Glass_from_VCD_Z_2_L_nil_P_1_to_Anneal_Z_1_L_1_P_10 1077
1077 Coat_1_fn 1078
1078 Time_1_second 1079
1079 Transfer_Glass_from_VCD_Z_2_L_nil_P_1_to_Anneal_Z_1_L_1_P_10_fn 1080
1080 Anneal_in_Anneal_Z_1_L_1_P_10 1081
</TransRel>
""";

            var model = InvokeParseSchedulingModel(service, content);

            Assert.AreEqual(0, model.CoatAnnealTimerPlans.Count);
        }

        [TestMethod]
        public void ParseSchedulingModel_DoesNotPlanAnnealTimerBeforeCoatWaitForMismatchedAnnealPosition()
        {
            var service = new SchedulerFileService();
            var content = """
%  Init/Marked:   1/1
<Alphabet>
Coat_1 Transfer_Glass_from_VCD_Z_2_L_nil_P_1_to_Anneal_Z_1_L_1_P_10 Coat_1_fn Transfer_Glass_from_VCD_Z_2_L_nil_P_1_to_Anneal_Z_1_L_1_P_10_fn Anneal_in_Anneal_Z_1_L_1_P_11
</Alphabet>
<TransRel>
1075 Coat_1 1076
1076 Transfer_Glass_from_VCD_Z_2_L_nil_P_1_to_Anneal_Z_1_L_1_P_10 1077
1077 Coat_1_fn 1078
1078 Transfer_Glass_from_VCD_Z_2_L_nil_P_1_to_Anneal_Z_1_L_1_P_10_fn 1079
1079 Anneal_in_Anneal_Z_1_L_1_P_11 1080
</TransRel>
""";

            var model = InvokeParseSchedulingModel(service, content);

            Assert.AreEqual(0, model.CoatAnnealTimerPlans.Count);
        }

        [TestMethod]
        public void ParseSchedulingModel_DoesNotPlanAnnealTimerBeforeCoatWaitWhenTimeSeparatesAnnealTimer()
        {
            var service = new SchedulerFileService();
            var content = """
%  Init/Marked:   1/1
<Alphabet>
Coat_1 Transfer_Glass_from_VCD_Z_2_L_nil_P_1_to_Anneal_Z_1_L_1_P_10 Coat_1_fn Transfer_Glass_from_VCD_Z_2_L_nil_P_1_to_Anneal_Z_1_L_1_P_10_fn Anneal_in_Anneal_Z_1_L_1_P_10
</Alphabet>
<TransRel>
1075 Coat_1 1076
1076 Transfer_Glass_from_VCD_Z_2_L_nil_P_1_to_Anneal_Z_1_L_1_P_10 1077
1077 Coat_1_fn 1078
1078 Transfer_Glass_from_VCD_Z_2_L_nil_P_1_to_Anneal_Z_1_L_1_P_10_fn 1079
1079 Time_1_second 1080
1080 Anneal_in_Anneal_Z_1_L_1_P_10 1081
</TransRel>
""";

            var model = InvokeParseSchedulingModel(service, content);

            Assert.AreEqual(0, model.CoatAnnealTimerPlans.Count);
        }

        [TestMethod]
        public void ParseSchedulingModel_DoesNotPlanAnnealTimerBeforeCoatWaitForNonVcdTransfer()
        {
            var service = new SchedulerFileService();
            var content = """
%  Init/Marked:   1/1
<Alphabet>
Coat_1 Coat_1_fn Transfer_Glass_from_Wait_Z_2_L_1_P_1_to_Anneal_Z_1_L_1_P_10_fn Anneal_in_Anneal_Z_1_L_1_P_10
</Alphabet>
<TransRel>
1075 Coat_1 1076
1076 Coat_1_fn 1077
1077 Transfer_Glass_from_Wait_Z_2_L_1_P_1_to_Anneal_Z_1_L_1_P_10_fn 1078
1078 Anneal_in_Anneal_Z_1_L_1_P_10 1079
</TransRel>
""";

            var model = InvokeParseSchedulingModel(service, content);

            Assert.AreEqual(0, model.CoatAnnealTimerPlans.Count);
        }

        [TestMethod]
        public void ParseSchedulingModel_DoesNotBindEarlierCoatFnAcrossAnotherCoatFn()
        {
            var service = new SchedulerFileService();
            var content = """
%  Init/Marked:   1/1
<Alphabet>
Coat_1_fn Coat_2_fn Transfer_Glass_from_VCD_Z_2_L_nil_P_1_to_Anneal_Z_1_L_1_P_10_fn Anneal_in_Anneal_Z_1_L_1_P_10
</Alphabet>
<TransRel>
1075 Coat_1_fn 1076
1076 Coat_2_fn 1077
1077 Transfer_Glass_from_VCD_Z_2_L_nil_P_1_to_Anneal_Z_1_L_1_P_10_fn 1078
1078 Anneal_in_Anneal_Z_1_L_1_P_10 1079
</TransRel>
""";

            var model = InvokeParseSchedulingModel(service, content);

            Assert.AreEqual(1, model.CoatAnnealTimerPlans.Count);
            Assert.AreEqual("Coat_2_fn", model.CoatAnnealTimerPlans.Single().CoatFnEvent);
        }

        [TestMethod]
        public void ParseSchedulingModel_KeepsAnnealTimerStartInsideNestedDispenseScope()
        {
            var service = new SchedulerFileService();
            var schedulingText = string.Join("\n", new[]
            {
                "<InitialState> 289 </InitialState>",
                "<TransRel>",
                "289 Coat_1 290",
                "290 AirPurge_1 291",
                "291 Time_1_second 292",
                "292 Time_1_second 293",
                "293 Time_1_second 294",
                "294 Time_1_second 295",
                "295 Time_1_second 296",
                "296 Time_1_second 297",
                "297 AirPurge_1_fn 298",
                "298 Pip_4_Asp_110_in_Lqd_Z_2_A2 299",
                "299 Time_1_second 300",
                "300 Time_1_second 301",
                "301 Time_1_second 302",
                "302 Time_1_second 303",
                "303 Anneal_in_Anneal_Z_1_L_1_P_1_fn 304",
                "304 Transfer_Glass_from_Anneal_Z_1_L_1_P_1_to_Anneal_Z_2_L_1_P_1 305",
                "305 Time_1_second 306",
                "306 Time_1_second 307",
                "307 Time_1_second 308",
                "308 Time_1_second 309",
                "309 Time_1_second 310",
                "310 Liquid_Asp_fn 311",
                "311 Pip_4_Disp_110_in_Coat_Z_1_L_nil_P_1 312",
                "312 Time_1_second 313",
                "313 Time_1_second 314",
                "314 Transfer_Glass_from_Anneal_Z_1_L_1_P_1_to_Anneal_Z_2_L_1_P_1_fn 315",
                "315 Anneal_in_Anneal_Z_2_L_1_P_1 316",
                "316 Time_1_second 317",
                "317 Time_1_second 318",
                "318 Time_1_second 319",
                "319 VCD_1_fn 320",
                "320 Pip_4_Disp_110_in_Coat_Z_1_L_nil_P_1_fn 321",
                "321 Coat_1_fn 322",
                "</TransRel>"
            });

            var model = InvokeParseSchedulingModel(service, schedulingText);
            var annealStartEvent = "Anneal_in_Anneal_Z_2_L_1_P_1";
            Assert.AreEqual(1, model.Transitions.Count(x => x.Event == annealStartEvent));

            var parameters = new SchedulerParameterModel();
            var nodes = new Scheduler(model, new AiController(parameters)).ExecuteSchedule(parameters);
            var startTimers = nodes.OfType<WindowBusiness.Model.LogicCommandsModel.StartTimerModel>().ToList();

            Assert.AreEqual(1, startTimers.Count(x => x.TimerId == "17"));
        }

        [TestMethod]
        public void ExecuteSchedule_KeepsTransferWaitWhenAnnealTimerStartsBeforeCoatWait()
        {
            var transferEvent = "Transfer_Glass_from_VCD_Z_2_L_nil_P_1_to_Anneal_Z_1_L_1_P_10";
            var controller = new AiController(new SchedulerParameterModel());
            var scheduler = new Scheduler(new SchedulingModel
            {
                InitialState = 1,
                MarkedState = 6,
                Transitions = new List<StateTransition>
                {
                    Transition(1, "AirPurge_1", 2),
                    Transition(2, transferEvent, 3),
                    Transition(3, "Coat_1_fn", 4),
                    Transition(4, transferEvent + "_fn", 5),
                    Transition(5, "Anneal_in_Anneal_Z_1_L_1_P_10", 6)
                },
                CoatAnnealTimerPlans = new List<CoatAnnealTimerPlan>
                {
                    new()
                    {
                        CoatFnTransitionState = 3,
                        TransferFnTransitionState = 4,
                        AnnealTimerTransitionState = 5
                    }
                }
            }, controller);

            var nodes = scheduler.ExecuteSchedule(new SchedulerParameterModel()).ToList();

            Assert.IsTrue(nodes.OfType<WindowBusiness.Model.LogicCommandsModel.SubroutineExecuteModel>().Any(x =>
                x.SubroutineType == AE.MatX.Model.Enums.SubroutineType.Wait
                && x.TaskName.StartsWith("Transfer_Glass", StringComparison.OrdinalIgnoreCase)));
            Assert.AreEqual(1, nodes.Count(x => x is WindowBusiness.Model.LogicCommandsModel.StartTimerModel));
        }

        [TestMethod]
        public void ParseSchedulingModel_BindsWftTranInsideDropTipsScope()
        {
            var service = new SchedulerFileService();
            var content = """
%  Init/Marked:   1/1
<Alphabet>
Drop_tips Anneal_in_Anneal_Z_1_L_1_P_1_fn Transfer_Glass_from_Anneal_Z_1_L_1_P_1_to_Wait_Z_1_L_1_P_1 Drop_tips_fn Transfer_Glass_from_Anneal_Z_1_L_1_P_1_to_Wait_Z_1_L_1_P_1_fn
</Alphabet>
<TransRel>
1 Drop_tips 2
2 Anneal_in_Anneal_Z_1_L_1_P_1_fn 3
3 Transfer_Glass_from_Anneal_Z_1_L_1_P_1_to_Wait_Z_1_L_1_P_1 4
4 Drop_tips_fn 5
5 Transfer_Glass_from_Anneal_Z_1_L_1_P_1_to_Wait_Z_1_L_1_P_1_fn 6
</TransRel>
""";

            var model = InvokeParseSchedulingModel(service, content);

            var plan = model.WftTranPlans.Single(x => x.AnchorEvent == "Drop_tips");
            Assert.AreEqual("Anneal_in_Anneal_Z_1_L_1_P_1_fn", plan.AnnealFnEvent);
            Assert.AreEqual("Transfer_Glass_from_Anneal_Z_1_L_1_P_1_to_Wait_Z_1_L_1_P_1", plan.TransferEvent);
            Assert.AreEqual("Transfer_Glass_from_Anneal_Z_1_L_1_P_1_to_Wait_Z_1_L_1_P_1_fn", plan.TransferFnEvent);
            Assert.IsTrue(plan.AnchorTransitionState > 0);
            Assert.IsTrue(plan.AnnealFnTransitionState > 0);
            Assert.IsTrue(plan.TransferTransitionState > 0);
            Assert.AreEqual(0, plan.TransferFnTransitionState);
        }

        [TestMethod]
        public void ParseSchedulingModel_BindsVcdTransInsideDropTipsScope()
        {
            var service = new SchedulerFileService();
            var content = """
%  Init/Marked:   1/1
<Alphabet>
Drop_tips VCD_1_fn Transfer_Glass_from_VCD_Z_1_L_nil_P_1_to_Anneal_Z_1_L_1_P_1 Drop_tips_fn Transfer_Glass_from_VCD_Z_1_L_nil_P_1_to_Anneal_Z_1_L_1_P_1_fn
</Alphabet>
<TransRel>
1 Drop_tips 2
2 VCD_1_fn 3
3 Transfer_Glass_from_VCD_Z_1_L_nil_P_1_to_Anneal_Z_1_L_1_P_1 4
4 Drop_tips_fn 5
5 Transfer_Glass_from_VCD_Z_1_L_nil_P_1_to_Anneal_Z_1_L_1_P_1_fn 6
</TransRel>
""";

            var model = InvokeParseSchedulingModel(service, content);

            var plan = model.VcdTransPlans.Single(x => x.AnchorEvent == "Drop_tips");
            Assert.AreEqual("VCD_1_fn", plan.VcdFnEvent);
            Assert.AreEqual("Transfer_Glass_from_VCD_Z_1_L_nil_P_1_to_Anneal_Z_1_L_1_P_1", plan.TransferEvent);
            Assert.AreEqual("Transfer_Glass_from_VCD_Z_1_L_nil_P_1_to_Anneal_Z_1_L_1_P_1_fn", plan.TransferFnEvent);
            Assert.IsTrue(plan.AnchorTransitionState > 0);
            Assert.IsTrue(plan.VcdFnTransitionState > 0);
            Assert.IsTrue(plan.TransferTransitionState > 0);
            Assert.IsTrue(plan.TransferFnTransitionState > 0);
        }

        [TestMethod]
        public void ParseSchedulingModel_DoesNotBindWftTranInsideDropTipsScopeWhenTimeSeparatesTransfer()
        {
            var service = new SchedulerFileService();
            var content = """
%  Init/Marked:   1/1
<Alphabet>
Drop_tips Anneal_in_Anneal_Z_1_L_1_P_1_fn Transfer_Glass_from_Anneal_Z_1_L_1_P_1_to_Wait_Z_1_L_1_P_1 Drop_tips_fn Transfer_Glass_from_Anneal_Z_1_L_1_P_1_to_Wait_Z_1_L_1_P_1_fn
</Alphabet>
<TransRel>
1 Drop_tips 2
2 Anneal_in_Anneal_Z_1_L_1_P_1_fn 3
3 Time_1_second 4
4 Transfer_Glass_from_Anneal_Z_1_L_1_P_1_to_Wait_Z_1_L_1_P_1 5
5 Drop_tips_fn 6
6 Transfer_Glass_from_Anneal_Z_1_L_1_P_1_to_Wait_Z_1_L_1_P_1_fn 7
</TransRel>
""";

            var model = InvokeParseSchedulingModel(service, content);

            Assert.IsFalse(model.WftTranPlans.Any(x => x.AnchorEvent == "Drop_tips"));
        }

        [TestMethod]
        public void ParseSchedulingModel_DoesNotBindVcdTransInsideDropTipsScopeWhenTimeSeparatesTransfer()
        {
            var service = new SchedulerFileService();
            var content = """
%  Init/Marked:   1/1
<Alphabet>
Drop_tips VCD_1_fn Transfer_Glass_from_VCD_Z_1_L_nil_P_1_to_Anneal_Z_1_L_1_P_1 Drop_tips_fn Transfer_Glass_from_VCD_Z_1_L_nil_P_1_to_Anneal_Z_1_L_1_P_1_fn
</Alphabet>
<TransRel>
1 Drop_tips 2
2 VCD_1_fn 3
3 Time_1_second 4
4 Transfer_Glass_from_VCD_Z_1_L_nil_P_1_to_Anneal_Z_1_L_1_P_1 5
5 Drop_tips_fn 6
6 Transfer_Glass_from_VCD_Z_1_L_nil_P_1_to_Anneal_Z_1_L_1_P_1_fn 7
</TransRel>
""";

            var model = InvokeParseSchedulingModel(service, content);

            Assert.IsFalse(model.VcdTransPlans.Any(x => x.AnchorEvent == "Drop_tips"));
        }

        [TestMethod]
        public void ParseSchedulingModel_PreservesOriginalStatesWhenNormalizingCoatWaitBeforeAsp()
        {
            var inputEvents = new[]
            {
                "Coat_1", "Time_1_second", "Pip_1_Asp_100_in_Lqd_Z_1_A1",
                "Time_1_second", "Liquid_Asp_fn", "Coat_1_fn"
            };
            var content = "<InitialState> 101 </InitialState>\n<TransRel>\n"
                + string.Join("\n", inputEvents.Select((eventName, index) => $"{index + 101} {eventName} {index + 102}"))
                + "\n</TransRel>";

            var model = InvokeParseSchedulingModel(new SchedulerFileService(), content);

            Assert.AreEqual(101, model.Transitions.Single(x => x.Event == "Coat_1").OriginalState);
            Assert.AreEqual(103, model.Transitions.Single(x => x.Event == "Pip_1_Asp_100_in_Lqd_Z_1_A1").OriginalState);
            Assert.AreEqual(106, model.Transitions.Single(x => x.Event == "Coat_1_fn").OriginalState);
            Assert.AreEqual(0, model.Transitions.Single(x => x.Event == "WaitTime_1").OriginalState);
        }

        [TestMethod]
        public void ExecuteSchedule_DoesNotConsumeRealStatesCollidingWithFallbackOriginalStates()
        {
            var serialTransfer = "Transfer_Glass_from_Anneal_Z_2_L_1_P_6_to_Wait_Z_3_L_1_P_6";
            var oldTransfer = "Transfer_Glass_from_Anneal_Z_2_L_1_P_1_to_Wait_Z_1_L_1_P_1";
            var model = new SchedulingModel
            {
                InitialState = 1,
                MarkedState = 5,
                Transitions = new List<StateTransition>
                {
                    Transition(1, "Coat_1", 2),
                    Transition(2, "Anneal_in_Anneal_Z_2_L_1_P_6_fn", 3),
                    Transition(3, serialTransfer, 4),
                    Transition(4, "Coat_1_fn", 5)
                },
                WftTranPlans = new List<WftTranPlan>
                {
                    new()
                    {
                        AnchorTransitionState = 1,
                        AnchorEvent = "Coat_1",
                        AnnealFnOriginalState = 2,
                        AnnealFnTransitionState = 0,
                        AnnealFnEvent = "Anneal_in_Anneal_Z_2_L_1_P_1_fn",
                        TransferOriginalState = 3,
                        TransferTransitionState = 0,
                        TransferEvent = oldTransfer,
                        TransferFnTransitionState = 0,
                        TransferFnEvent = oldTransfer + "_fn",
                        StartsAfterCoatStart = true
                    }
                }
            };
            var parameters = new SchedulerParameterModel();
            var scheduler = new Scheduler(model, new AiController(parameters));

            var nodes = scheduler.ExecuteSchedule(parameters).ToList();
            var consumed = (IEnumerable<int>)typeof(Scheduler)
                .GetField("_consumedStates", BindingFlags.Instance | BindingFlags.NonPublic)!.GetValue(scheduler)!;
            Assert.IsFalse(consumed.Contains(2));
            Assert.IsFalse(consumed.Contains(3));
            var waitIndex = nodes.FindIndex(x => x is WindowBusiness.Model.LogicCommandsModel.WaitForTimerModel wait && wait.TimerId == "22");
            var transferIndex = nodes.FindIndex(x => x is WindowBusiness.Model.GRACommandsModel.TransferModel transfer
                && transfer.PlaceMentPosition == "WaitArea3" && transfer.PlaceMentPoint == "6");
            Assert.IsTrue(waitIndex >= 0);
            Assert.IsTrue(transferIndex > waitIndex);

            var routine = nodes.OfType<WindowBusiness.Model.LogicCommandsModel.SubroutineModel>()
                .Single(x => x.Name.StartsWith("WftTran", StringComparison.OrdinalIgnoreCase));
            Assert.IsTrue(routine.Children.OfType<WindowBusiness.Model.LogicCommandsModel.WaitForTimerModel>().Any(x => x.TimerId == "17"));
            Assert.IsTrue(routine.Children.OfType<WindowBusiness.Model.GRACommandsModel.TransferModel>().Any(x =>
                x.PlaceMentPosition == "WaitArea1" && x.PlaceMentPoint == "1"));
        }

        [DataTestMethod]
        [DataRow(6, "22", 1, 3, 6)]
        [DataRow(12, "28", 2, 4, 4)]
        public void ExecuteSchedule_DoesNotBindFilteredAnnealCompletionToLaterOccurrences(int position, string timerId, int oldWaitZone, int newWaitZone, int waitPosition)
        {
            var annealEvent = $"Anneal_in_Anneal_Z_2_L_1_P_{position}";
            var oldTransfer = $"Transfer_Glass_from_Anneal_Z_2_L_1_P_{position}_to_Wait_Z_{oldWaitZone}_L_1_P_{waitPosition}";
            var newTransfer = $"Transfer_Glass_from_Anneal_Z_2_L_1_P_{position}_to_Wait_Z_{newWaitZone}_L_1_P_{waitPosition}";
            var inputEvents = new[]
            {
                "Coat_1", "Drop_tips", "Time_1_second", annealEvent + "_fn",
                oldTransfer, "Time_1_second", "Drop_tips_fn", "Time_1_second",
                oldTransfer + "_fn", "Coat_1_fn", annealEvent, "Time_1_second",
                annealEvent + "_fn", newTransfer, "Time_1_second", newTransfer + "_fn",
                annealEvent + "_fn"
            };
            var content = "<InitialState> 1 </InitialState>\n<TransRel>\n"
                + string.Join("\n", inputEvents.Select((eventName, index) => $"{index + 1} {eventName} {index + 2}"))
                + "\n</TransRel>";

            var model = InvokeParseSchedulingModel(new SchedulerFileService(), content);
            var plan = model.WftTranPlans.Single(x => x.AnchorEvent == "Drop_tips");
            var completions = model.Transitions.Where(x => x.Event == annealEvent + "_fn").ToArray();

            Assert.AreEqual(4, plan.AnnealFnOriginalState);
            Assert.AreEqual(0, plan.AnnealFnTransitionState);
            Assert.AreEqual(2, completions.Length);
            CollectionAssert.AreEqual(new[] { 13, 17 }, completions.Select(x => x.OriginalState).ToArray());
            Assert.IsFalse(model.Transitions.Any(x => x.OriginalState == plan.AnnealFnOriginalState));

            var parameters = new SchedulerParameterModel();
            var scheduler = new Scheduler(model, new AiController(parameters));
            var nodes = scheduler.ExecuteSchedule(parameters).ToList();
            var consumed = (IEnumerable<int>)typeof(Scheduler)
                .GetField("_consumedStates", BindingFlags.Instance | BindingFlags.NonPublic)!.GetValue(scheduler)!;
            Assert.IsTrue(completions.All(x => !consumed.Contains(x.CurrentState)));

            var waitIndex = nodes.FindIndex(x => x is WindowBusiness.Model.LogicCommandsModel.WaitForTimerModel wait && wait.TimerId == timerId);
            var transferIndex = nodes.FindIndex(x => x is WindowBusiness.Model.GRACommandsModel.TransferModel transfer
                && transfer.PlaceMentPosition == $"WaitArea{newWaitZone}" && transfer.PlaceMentPoint == waitPosition.ToString());
            Assert.IsTrue(waitIndex >= 0);
            Assert.IsTrue(transferIndex > waitIndex);
            Assert.AreEqual(2, nodes.OfType<WindowBusiness.Model.LogicCommandsModel.WaitForTimerModel>().Count(x => x.TimerId == timerId));

            var routine = nodes.OfType<WindowBusiness.Model.LogicCommandsModel.SubroutineModel>()
                .Single(x => x.Name.StartsWith("WftTran", StringComparison.OrdinalIgnoreCase));
            Assert.IsTrue(routine.Children.OfType<WindowBusiness.Model.LogicCommandsModel.WaitForTimerModel>().Any(x => x.TimerId == timerId));
            Assert.IsTrue(routine.Children.OfType<WindowBusiness.Model.GRACommandsModel.TransferModel>().Any(x =>
                x.PlaceMentPosition == $"WaitArea{oldWaitZone}" && x.PlaceMentPoint == waitPosition.ToString()));
        }

        [TestMethod]
        public void ParseSchedulingModel_ThrowsWhenMatchingTransferFnIsMissing()
        {
            var service = new SchedulerFileService();
            var content = """
%  Init/Marked:   1/1
<Alphabet>
Transfer_A AirPurge_1
</Alphabet>
<TransRel>
1 Transfer_A 2
2 AirPurge_1 3
</TransRel>
""";

            var exception = Assert.ThrowsException<TargetInvocationException>(() => InvokeParseSchedulingModel(service, content));

            Assert.IsInstanceOfType(exception.InnerException, typeof(InvalidDataException));
            StringAssert.Contains(exception.InnerException!.Message, "Transfer_A_fn");
        }

        [DataTestMethod]
        [DataRow("Drop_tips", "Drop_tips_fn", true)]
        [DataRow("Drop_tips", "Drop_tips_fn", false)]
        [DataRow("Pip_1_Asp_100_in_Lqd_Z_1_A1", "Liquid_Asp_fn", true)]
        [DataRow("Pip_1_Asp_100_in_Lqd_Z_1_A1", "Liquid_Asp_fn", false)]
        [DataRow("Pip_1_Disp_100_in_Coat_Z_1_L_nil_P_1", "Pip_1_Disp_100_in_Coat_Z_1_L_nil_P_1_fn", true)]
        [DataRow("Pip_1_Disp_100_in_Coat_Z_1_L_nil_P_1", "Pip_1_Disp_100_in_Coat_Z_1_L_nil_P_1_fn", false)]
        public void ParseSchedulingModel_KeepsCoatEventsInsideNestedOperationWithinVcd(string operation, string completion, bool coatEndsInside)
        {
            var service = new SchedulerFileService();
            var inputEvents = new[]
            {
                "VCD_1", operation, "Coat_1", "Time_1_second",
                coatEndsInside ? "Coat_1_fn" : completion,
                coatEndsInside ? completion : "Coat_1_fn",
                "VCD_1_fn"
            };
            var content = "<InitialState> 1 </InitialState>\n<TransRel>\n"
                + string.Join("\n", inputEvents.Select((eventName, index) => $"{index + 1} {eventName} {index + 2}"))
                + "\n</TransRel>";

            var model = InvokeParseSchedulingModel(service, content);
            var events = model.Transitions.Select(t => t.Event).ToList();

            Assert.AreEqual(1, events.Count(x => x == "Coat_1"));
            Assert.AreEqual(1, events.Count(x => x == "Coat_1_fn"));
            Assert.AreEqual(1, events.Count(x => x == "VCD_1"));
            Assert.AreEqual(1, events.Count(x => x == "VCD_1_fn"));
            Assert.IsTrue(events.IndexOf("VCD_1") < events.IndexOf("Coat_1"));
            Assert.IsTrue(events.IndexOf("Coat_1") < events.IndexOf("Coat_1_fn"));
            Assert.IsTrue(events.IndexOf("Coat_1_fn") < events.IndexOf("VCD_1_fn"));
            if (operation == "Drop_tips")
            {
                Assert.IsFalse(events.Any(x => x.StartsWith("Time_", StringComparison.OrdinalIgnoreCase)
                    || x.StartsWith("WaitTime_", StringComparison.OrdinalIgnoreCase)));
            }
        }

        [TestMethod]
        public void ParseSchedulingModel_KeepsCoatCompletionInsideDropTipsWithinVcd()
        {
            var service = new SchedulerFileService();
            var content = """
<InitialState> 1 </InitialState>
<TransRel>
1 VCD_1 2
2 Coat_1 3
3 Drop_tips 4
4 Coat_1_fn 5
5 Drop_tips_fn 6
6 VCD_1_fn 7
</TransRel>
""";

            var model = InvokeParseSchedulingModel(service, content);
            var events = model.Transitions.Select(t => t.Event).ToList();

            Assert.AreEqual(1, events.Count(x => x == "Coat_1"));
            Assert.AreEqual(1, events.Count(x => x == "Coat_1_fn"));
            CollectionAssert.AreEqual(new[] { "VCD_1", "Coat_1", "Coat_1_fn", "VCD_1_fn" },
                events.Where(x => x == "VCD_1" || x == "Coat_1" || x == "Coat_1_fn" || x == "VCD_1_fn").ToArray());
        }

        [DataTestMethod]
        [DataRow("Pip_1_Asp_100_in_Lqd_Z_1_A1", "Liquid_Asp_fn")]
        [DataRow("Pip_1_Disp_100_in_Coat_Z_1_L_nil_P_1", "Pip_1_Disp_100_in_Coat_Z_1_L_nil_P_1_fn")]
        public void ParseSchedulingModel_DoesNotConsumeAnnealStartBeyondVcdScope(string operation, string completion)
        {
            var service = new SchedulerFileService();
            var annealStart = "Anneal_in_Anneal_Z_1_L_1_P_1";
            var inputEvents = new[] { "VCD_1", operation, "VCD_1_fn", annealStart, completion };
            var content = "<InitialState> 1 </InitialState>\n<TransRel>\n"
                + string.Join("\n", inputEvents.Select((eventName, index) => $"{index + 1} {eventName} {index + 2}"))
                + "\n</TransRel>";

            var model = InvokeParseSchedulingModel(service, content);
            var events = model.Transitions.Select(t => t.Event).ToList();

            Assert.AreEqual(1, events.Count(x => x == annealStart));
            Assert.AreEqual(1, events.Count(x => x == "VCD_1_fn"));
            Assert.IsTrue(events.IndexOf(annealStart) > events.IndexOf("VCD_1_fn"));
        }

        private static StateTransition Transition(int currentState, string eventName, int nextState)
        {
            return new StateTransition
            {
                CurrentState = currentState,
                Event = eventName,
                NextState = nextState
            };
        }

        private static SchedulingModel InvokeParseSchedulingModel(SchedulerFileService service, string content)
        {
            var method = typeof(SchedulerFileService).GetMethod("ParseSchedulingModel", BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public);
            return (SchedulingModel)method!.Invoke(service, new object[] { content })!;
        }

        private sealed class RecordingAiController : IAiController
        {
            private StateTransition? _annealTransition;
            private StateTransition? _transferTransition;

            public List<WftContextRecord> WftContextRecords { get; } = new();

            public Task ExecuteEvent(string eventName, CancellationToken cancellationToken = default)
            {
                return Task.CompletedTask;
            }

            public void SetAnnealTransferBeforeAirPurgeEndContext(bool shouldStartTransferAsync)
            {
            }

            public void SetWftTranBeforeCurrentEventContext(StateTransition? annealTransition, StateTransition? transferTransition, StateTransition? transferFnTransition, string? transferFnEvent)
            {
                _annealTransition = annealTransition;
                _transferTransition = transferTransition;
            }

            public void SetVcdTransBeforeCurrentEventContext(StateTransition? vcdFnTransition, StateTransition? transferTransition, StateTransition? transferFnTransition, string? transferFnEvent)
            {
            }

            public void SetTransferInsidePipsScopeContext(StateTransition? transferTransition)
            {
            }

            public void SetAnnealTimerBeforeCoatWaitContext(StateTransition? annealTimerTransition)
            {
            }

            public void SetAnnealTimerAfterVcdTransWaitContext(StateTransition? annealTimerTransition)
            {
            }

            public bool ExecuteEvent(StateTransition currNode, StateTransition nextNode, out int nodeout, out ObservableCollection<TreeNodeBase> treeNodes, SchedulerParameterModel schedulerParameterModel)
            {
                WftContextRecords.Add(new WftContextRecord(currNode.Event, _annealTransition, _transferTransition));
                nodeout = currNode.NextState;
                treeNodes = new ObservableCollection<TreeNodeBase>();
                return true;
            }

            public bool ExecuteRecipeEvent(List<RecipeParameter> recipeParameters, out ObservableCollection<TreeNodeBase> treeNodes)
            {
                treeNodes = new ObservableCollection<TreeNodeBase>();
                return true;
            }
        }

        private sealed record WftContextRecord(string Event, StateTransition? AnnealTransition, StateTransition? TransferTransition);
    }
}
