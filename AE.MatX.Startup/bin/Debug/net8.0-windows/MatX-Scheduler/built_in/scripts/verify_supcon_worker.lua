-- A worker reads immutable inputs and verifies exactly one constraint.
local json = dofile(arg[3])
dofile(arg[4]) -- function definitions, including the linear path comparator
local function read_json(filename)
    local file = assert(io.open(filename, "r"))
    local data = assert(json.decode(file:read("*a"))); file:close()
    return data
end
local plan = read_json(arg[1])
local task = assert(plan.tasks[assert(tonumber(arg[2]))])
local original, spec = faudes.Generator(), faudes.Generator()
original:Read(plan.original)
spec:Read(task.spec)
local controlled, clock = faudes.Alphabet(), faudes.Alphabet()
controlled:Read(plan.controlled)
clock:Read(plan.clock)
local checked = original:Copy()
faudes.SupTconNB(checked, controlled, controlled, clock, spec, checked)
faudes.Trim(checked, checked)
assert(not faudes.IsEmptyLanguage(checked) and Same_linear_scheduling_path(original, checked),
    "Direct CP-SAT path failed Supcon verification: " .. task.label)
