function Parallel_with_anneal_array()
    if Sys_param("anneal_bool") then
        local annealer_in_use = Sys_param("annealer_in_use")
        for i = 1, annealer_in_use do
            for j = 1, #anneal_array[i] do
                faudes.Parallel(Scheduling_String, anneal_array[i][j],
                                Scheduling_String)
            end
        end
        faudes.Trim(Scheduling_String, Scheduling_String)
    end
    return Scheduling_String
end

function Parallel_with_cooler_array()
    if Sys_param("cooling_bool") then
        local cooler_in_use = Sys_param("cooler_in_use")
        for i = 1, cooler_in_use do
            for j = 1, #cooler_array[i] do
                faudes.Parallel(Scheduling_String, cooler_array[i][j],
                                Scheduling_String)
            end
        end
        faudes.Trim(Scheduling_String, Scheduling_String)
    end
    return Scheduling_String
end

function Parallel_with_VCD_array()
    if Sys_param("VCD_bool") then
        local VCD_in_use = Sys_param("VCD_in_use")
        for i = 1, VCD_in_use do
            for j = 1, #VCD_array[i] do
                faudes.Parallel(Scheduling_String, VCD_array[i][j],
                                Scheduling_String)
            end
        end
        faudes.Trim(Scheduling_String, Scheduling_String)
    end
end

function Parallel_with_antisolvent_array()
    if Sys_param("antisolvent") then
        for i = 1, #coater_array do
            faudes.Parallel(coater_array[i], antisolvent_array[i],
                            coater_array[i])
            faudes.Trim(coater_array[i], coater_array[i])
        end
    end
end

function Parallel_with_air_quench_array()
    if Sys_param("air_quench_in_coat") then
        for i = 1, #coater_array do
            faudes.Parallel(coater_array[i], air_quench_array[i],
                            coater_array[i])
            faudes.Trim(coater_array[i], coater_array[i])
        end
    end
end

function Parallel_with_spec_between_coaters(des)
    local des2 = faudes.Generator()
    des2:Clear()
    if Sys_param("coater_in_use") > 1 then
        Configure_offset_between_Coaters_parameters()
        Build_sub_TTG_for_offset_between_Coaters()
        Build_TTG_for_offset_between_Coaters()
        faudes.Parallel(des, spec_between_coaters_array[1], des2)

        for i = 2, #spec_between_coaters_array do
            faudes.Parallel(des2, coater_array[i], des2)
            faudes.Parallel(des2, spec_between_coaters_array[i], des2)
        end
        faudes.Parallel(des2, coater_array[#coater_array], des2)
    else
        des2 = des:Copy()
    end

    faudes.Trim(des2, des2)
    return des2
end

function Parallel_with_Enter()
    faudes.Parallel(Scheduling_String, Ent, Scheduling_String)
    faudes.Trim(Scheduling_String, Scheduling_String)
end

function Parallel_with_Exit()
    faudes.Parallel(Scheduling_String, Ext, Scheduling_String)
    faudes.Trim(Scheduling_String, Scheduling_String)
end

function Parallel_with_TIP()
    faudes.Parallel(Scheduling_String, Pk_tip, Scheduling_String)
    faudes.Parallel(Scheduling_String, Drop_tip, Scheduling_String)
    faudes.Trim(Scheduling_String, Scheduling_String)
end

function Parallel_anneal_Allevent(des)
    for i = 1, Sys_param("annealer_in_use") do
        for j = 1, #anneal_array[i] do
            local tmp = Generate_ALLEVENT(anneal_array[i][j])
            faudes.Parallel(des, tmp, des)
        end
    end
    return des
end

function Parallel_cooling_Allevent(des)
    for i = 1, Sys_param("cooler_in_use") do
        for j = 1, #cooler_array[i] do
            local tmp = Generate_ALLEVENT(cooler_array[i][j])
            faudes.Parallel(des, tmp, des)
        end
    end
    return des
end

function Parallel_VCD_Allevent(des)
    for i = 1, Sys_param("VCD_in_use") do
        for j = 1, #VCD_array[i] do
            local tmp = Generate_ALLEVENT(VCD_array[i][j])
            faudes.Parallel(des, tmp, des)
        end
    end
    return des
end

function Build_Allevent()
    local ALL_3 = faudes.Generator()
    ALL_3:Clear()
    local ALL_4 = faudes.Generator()
    ALL_4:Clear()

    local ALL_5 = faudes.Generator()
    ALL_5:Clear()
    local ALL_6 = faudes.Generator()
    ALL_6:Clear()

    ALLEVENT_1 = faudes.Generator()
    ALLEVENT_1:Clear()

    ALLEVENT_1 = Generate_ALLEVENT(coater_array[1])
    if Sys_param("coater_in_use") > 1 then
        local coater_in_use = Sys_param("coater_in_use")
        for i = 2, coater_in_use do
            local tmp = Generate_ALLEVENT(coater_array[i])
            faudes.Parallel(ALLEVENT_1, tmp, ALLEVENT_1)
        end
    end

    ALLEVENT_2 = faudes.Generator()
    ALLEVENT_2:Clear()
    ALLEVENT_3 = faudes.Generator()
    ALLEVENT_3:Clear()
    ALLEVENT_4 = faudes.Generator()
    ALLEVENT_4:Clear()

    ALL_3 = Generate_ALLEVENT(Pk_tip)
    ALL_4 = Generate_ALLEVENT(Drop_tip)
    if not Multi_device_run_in_sequence then ALL_5 = Generate_ALLEVENT(Ent) end
    ALL_6 = Generate_ALLEVENT(Ext)

    faudes.Parallel(ALLEVENT_1, ALL_3, ALLEVENT_1)
    faudes.Parallel(ALLEVENT_1, ALL_4, ALLEVENT_2)

    if Sys_param("anneal_bool") then
        ALLEVENT_2 = Parallel_anneal_Allevent(ALLEVENT_2)
    end

    if Sys_param("VCD_bool") then
        if Sys_param("cooling_bool") then
            ALLEVENT_2 = Parallel_cooling_Allevent(ALLEVENT_2)
        end
        ALLEVENT_2 = Parallel_VCD_Allevent(ALLEVENT_2)
    end
    if Multi_device_run_in_sequence then
        ALLEVENT_3 = ALLEVENT_2:Copy()
    else
        faudes.Parallel(ALLEVENT_2, ALL_5, ALLEVENT_3)
    end
    faudes.Parallel(ALLEVENT_3, ALL_6, ALLEVENT_4)
end

function Build_Specs()
    ROBOT = Robot_Spec(Rob_Pick_4, Rob_Put_4)
    --   ROBOT:StateNamesEnabled(false)
    local wait_zone_in_use = Sys_param("wait_zone_in_use")
    if level > wait_zone_in_use then Enter_Exit_Spec = Enter_Exit_Wait_Zone() end

    local tmp_sigma
    local tmp_spec = faudes.Generator()
    tmp_spec:Clear()

   
    if not Robot_depos_mutex_bool then
        depos_spec = Depos_spec()
    end

    air_quench_spec = Air_Quench_spec()
    film_spec = Film_spec()
    get_tip_spec = Get_tip_spec()
    drop_tip_spec = Drop_tip_spec()

    --  first use of robots
    local tmp_robot = Robot_Spec(Rob_Pick_1, Rob_Put_1)

if Sys_param("air_quench_in_coat") then
    if Robot_depos_mutex_bool then
        -- Mutex: no depos spec, but air quench must be included
        tmp_spec = air_quench_spec:Copy()
    else
        -- No mutex: include both depos and air quench
        faudes.Parallel(depos_spec, air_quench_spec, tmp_spec)
    end
else
    if not Robot_depos_mutex_bool then
        -- No mutex and no air quench: only depos spec
        tmp_spec = depos_spec:Copy()
    end
end

    local function parallel_all_to_target(target, gen_list)
        for _, gen in ipairs(gen_list) do
            faudes.Parallel(target, gen, target)
        end
        --      target:StateNamesEnabled(false)
    end

    Spec_1 = ALLEVENT_1:Copy()
    parallel_all_to_target(Spec_1, {tmp_robot, get_tip_spec, drop_tip_spec})

    --  second use of robots
    local tmp_robot_2 = Robot_Spec(Rob_Pick_2, Rob_Put_2)

    Spec_2 = ALLEVENT_2:Copy()
    parallel_all_to_target(Spec_2, {tmp_robot_2})

    if Sys_param("anneal_bool") and num > Sys_param("place_in_an_annealer") *
        Sys_param("annealer_in_use") then
        local anneal_spec_des = faudes.Generator()
        anneal_spec_des:Clear()
        anneal_spec_des = Anneal_order_spec()
        faudes.Parallel(Spec_2, anneal_spec_des, Spec_2)
    end

    if Sys_param("cooling_bool") then
        local cooler_in_use = Sys_param("cooler_in_use")
        for i = 1, cooler_in_use do
            local cooler_spec_des = Cooler_spec(i)
            faudes.Parallel(Spec_2, cooler_spec_des, Spec_2)
        end
    end

    if Sys_param("VCD_bool") then
        local VCD_in_use = Sys_param("VCD_in_use")
        for i = 1, VCD_in_use do
            local VCD_spec_des = VCD_spec(i)
            faudes.Parallel(Spec_2, VCD_spec_des, Spec_2)
        end
    end

    --  third use of robots
    --   if not Multi_device_run_in_sequence then
    local tmp_robot_3 = Robot_Spec(Rob_Pick_3, Rob_Put_3)

    Spec_3 = ALLEVENT_3:Copy()
    parallel_all_to_target(Spec_3, {tmp_robot_3})
    --   end
    --  fourth use of robots
    Spec_4 = ALLEVENT_4:Copy()

if Robot_depos_mutex_bool and
   not Sys_param("air_quench_in_coat") then
    -- Mutex + no air quench: no depos/air-quench spec
    parallel_all_to_target(Spec_4, {film_spec, ROBOT})
else
    parallel_all_to_target(Spec_4, {tmp_spec, film_spec, ROBOT})
end

    if (level > wait_zone_in_use) and (not Multi_device_run_in_sequence) then
        parallel_all_to_target(Spec_4, {Enter_Exit_Spec})
    end
end

function Prepare_generators()
    Configure_plant_parameters()
    Configure_sub_TTG()
    Configure_TTG()
    Parallel_with_antisolvent_array()
    Parallel_with_air_quench_array()
    Extract_events_from_structure()
    SetSigmaPrio()
    Build_Allevent()
    Build_Specs()
end

function Prepare_generators_2()
    in_coater_spec = faudes.Generator()
    in_coater_spec:Clear()

    Configure_offset_in_Coater_1_parameters()
    Build_sub_TTG_for_offset_in_Coater_1()
    in_coater_spec = Build_TTG_for_offset_in_Coater_1()
end

function exception() return deposition_con + deposition_unc end

function Supcon_1()
    Scheduling_String = Parallel_with_spec_between_coaters(Cot_String)
    --   Scheduling_String:StateNamesEnabled(false)

    Parallel_with_TIP()
    print("synthsis wrt coaters. ")

    SUPCON(Scheduling_String, Spec_1, Con_1)

    local tmp = faudes.Alphabet()
    tmp = exception()

    ShapeMSL(Scheduling_String, SigmaPrio, EvtSet_Time(), tmp)
    faudes.Trim(Scheduling_String, Scheduling_String)
end

function Supcon_2()
    if Sys_param("VCD_bool") or Sys_param("anneal_bool") then
        print("synthsis wrt VCD and/or annealing. ")
        if Sys_param("cooling_bool") then Parallel_with_cooler_array() end
        Parallel_with_VCD_array()
        Parallel_with_anneal_array()
        SUPCON(Scheduling_String, Spec_2, Con_2)
        local tmp = faudes.Alphabet()
        tmp = exception()
        ShapeMSL(Scheduling_String, SigmaPrio, EvtSet_Time(), tmp)
        faudes.Trim(Scheduling_String, Scheduling_String)
    end
end

function Supcon_3()
    Parallel_with_Enter()

    if level > Sys_param("wait_zone_in_use") then
        Parallel_with_Exit()
    else
        print("synthsis wrt entering wait area. ")

        SUPCON(Scheduling_String, Spec_3, Con_3)
        local tmp = faudes.Alphabet()
        tmp = exception()
        ShapeMSL(Scheduling_String, SigmaPrio, EvtSet_Time(), tmp)
        faudes.Trim(Scheduling_String, Scheduling_String)
    end
end

function Supcon_4()
    if level < Sys_param("wait_zone_in_use") or level ==
        Sys_param("wait_zone_in_use") then
        Parallel_with_Exit()
        print("synthsis wrt exiting wait area and filming. ")
    else
        print("synthsis wrt entering and exiting wait area and filming. ")
    end
    SUPCON(Scheduling_String, Spec_4, Con_4)
    local tmp = faudes.Alphabet()
    tmp:Clear()
    ShapeMSL(Scheduling_String, SigmaPrio, EvtSet_Time(), tmp)
    faudes.Trim(Scheduling_String, Scheduling_String)
end

function Supcons()
    Supcon_1() -- coating
    if not faudes.IsEmptyLanguage(Scheduling_String) then
        Supcon_2() -- annealing and VCD
        if not faudes.IsEmptyLanguage(Scheduling_String) then
            Supcon_3() -- enter wait area
            if not faudes.IsEmptyLanguage(Scheduling_String) then
                Supcon_4() -- exit  wait area
            else
                io.write("scheduling not found, increase ")
            end
        else
            io.write("scheduling not found, increase ")
        end
    else
        io.write("scheduling not found, increase ")
    end
end

function Circle()
    --    final_string_found = false -- true means find the final string in the outer level

    --      for t = 0, 0 do
    for t = out_lower_bound, out_upper_bound do
        if t == 0 then
            print("time between adjacent glasses in a coater = ", t)
        else
            print("time between adjacent glasses increase to  ", t)
        end
        -- initializing
        offset_in_coater = t

        Cot_String = faudes.Generator()
        Cot_String:Clear()

        Prepare_generators_2() -- Preparing the plants used in the circle
        faudes.Parallel(coater_array[1], in_coater_spec, Cot_String)

        if Sys_param("coater_in_use") > 1 then
            print("parallel with offset between coaters. ") -- second level cycle
            --                       for tt = 8, 8 do
            for tt = in_lower_bound, in_upper_bound do
                offset_between_coater = tt
                Scheduling_String = faudes.Generator()
                Scheduling_String:Clear()

                if Sys_param("coater_in_use") > 1 then
                    if tt == 0 then
                        print("offset between different coaters = ", tt)
                    else
                        print("to  ", tt)
                    end
                end
                Supcons()
                if String_Found() then
                    found_out_bound = t
                    found_in_bound = tt
                    break
                end
            end
        else
            Scheduling_String = faudes.Generator()
            Scheduling_String:Clear()
            Supcons()
            if String_Found() then
                found_out_bound = t
                break
            end
        end
        if final_string_found then break end
    end
end

function step_1()
    for i = 2, Sys_param("coater_in_use") do
        faudes.Parallel(Scheduling_String, coater_array[i], Scheduling_String)
    end

    --       Scheduling_String:Write("Scheduling_String.gen")
    --   Scheduling_String:GraphWrite("Scheduling_String.jpg")

    Parallel_with_TIP()

    if Sys_param("VCD_bool") then
        if Sys_param("cooling_bool") then Parallel_with_cooler_array() end
        Parallel_with_VCD_array()
    end

    if Sys_param("anneal_bool") then Parallel_with_anneal_array() end

    --     faudes.Parallel(Scheduling_String, Spec_2, Scheduling_String)
    --            Scheduling_String:Write("Scheduling_String.gen")
    --            Scheduling_String:GraphWrite("Scheduling_String.jpg")

    SUPCON(Scheduling_String, Spec_2, Con_2)

    local tmp = faudes.Alphabet()
    if AI_Scheduling then tmp:Clear() end

    ShapeMSL(Scheduling_String, SigmaPrio, EvtSet_Time(), tmp)
    faudes.Trim(Scheduling_String, Scheduling_String)
end

function step_2()
    faudes.Parallel(Scheduling_String, Ent, Scheduling_String)

    SUPCON(Scheduling_String, Spec_3, Con_3)
    local tmp = faudes.Alphabet()
    if AI_Scheduling then tmp:Clear() end
    ShapeMSL(Scheduling_String, SigmaPrio, EvtSet_Time(), tmp)
    faudes.Trim(Scheduling_String, Scheduling_String)
end

function step_3()
    faudes.Parallel(Scheduling_String, Ext, Scheduling_String)
    if AI_Scheduling and not Multi_device_run_in_sequence then
        faudes.Parallel(Scheduling_String, Flip_order_spec(), Scheduling_String)
    end
    SUPCON(Scheduling_String, Spec_4, Con_4) -- all spec here

    local tmp = faudes.Alphabet()
    if AI_Scheduling then tmp:Clear() end
    ShapeMSL(Scheduling_String, SigmaPrio, EvtSet_Time(), tmp)
    faudes.Trim(Scheduling_String, Scheduling_String)
end

function Verify_CP_SAT_string()
    Scheduling_String = faudes.Generator()
    Scheduling_String:Clear()
    Scheduling_String = coater_array[1]:Copy()

    local action = "verifying"
    print("step 1: " .. action .. " glasses...")
    step_1()

    --      Scheduling_String:Write("Scheduling_String.gen")
    --        Scheduling_String:GraphWrite("Scheduling_String.jpg")

    if Multi_device_run_in_sequence then
        print("step 2: " .. action .. " carrier exit and filming...")
    else
        print("step 2: " .. action .. " carrier entrance...")
        step_2()
        print("step 3: " .. action .. " carrier exit and filming...")
    end

    step_3()

    --          Scheduling_String:Write("Scheduling_String.gen")
    --          Scheduling_String:GraphWrite("Scheduling_String.jpg")

    String_Found()
end

-- Exact linear-path comparison avoids general automata-language equivalence costs.
function Same_linear_scheduling_path(left, right)
    local li, ri = left:InitStatesBegin(), right:InitStatesBegin()
    if li == left:InitStatesEnd() or ri == right:InitStatesEnd() then return false end
    local ls, rs = li:Index(), ri:Index()
    for _ = 1, left:Size() + right:Size() do
        if left:ExistsMarkedState(ls) ~= right:ExistsMarkedState(rs) then return false end
        local lt, rt = left:TransRelBegin(ls), right:TransRelBegin(rs)
        local le, re = left:TransRelEnd(ls), right:TransRelEnd(rs)
        if lt == le or rt == re then return lt == le and rt == re end
        if lt:Ev() ~= rt:Ev() then return false end
        local ln, rn = lt:X2(), rt:X2()
        lt:Inc(); rt:Inc()
        if lt ~= le or rt ~= re then return false end
        ls, rs = ln, rn
    end
    return false
end

function Verify_direct_CP_SAT_path()
    final_string_found = false
    local original = (cp_sat_validation_path or Scheduling_String):Copy()
    local all = Generate_ALLEVENT(original)
    local tasks = {}
    local function verify(single_spec, label)
        local spec = faudes.Generator()
        faudes.Parallel(all, single_spec, spec)
        tasks[#tasks+1] = {spec=spec, label=label}
    end
    verify(Robot_Spec(Rob_Pick_2, Rob_Put_2), "glass robot")
    if Sys_param("anneal_bool") and num > Sys_param("place_in_an_annealer") * Sys_param("annealer_in_use") then
        verify(Anneal_order_spec(), "annealer order")
    end
    if Sys_param("cooling_bool") then
        for i = 1, Sys_param("cooler_in_use") do verify(Cooler_spec(i), "cooler " .. i) end
    end
    if Sys_param("VCD_bool") then
        for i = 1, Sys_param("VCD_in_use") do verify(VCD_spec(i), "VCD " .. i) end
    end
    verify(Robot_Spec(Rob_Pick_4, Rob_Put_4), "robot including carriers and flip")
    if not Robot_depos_mutex_bool then verify(Depos_spec(), "deposition") end
    if Sys_param("air_quench_in_coat") then verify(Air_Quench_spec(), "air quench") end
    verify(Film_spec(), "film")
    if not Multi_device_run_in_sequence then
        if level > Sys_param("wait_zone_in_use") then
            for zone = 1, Sys_param("wait_zone_in_use") do
                verify(Enter_Exit_Wait_Zone(zone), "wait zone " .. zone)
            end
        end
        for group = 1, math.ceil(level / 12) do
            verify(Flip_order_spec(group), "flip group " .. group)
        end
    end
    dofile(script_path .. "parallel_supcon_validation.lua")
    Run_parallel_supcon_verification(original, tasks)
    String_Found()
end

function Simulation()
    direct_cp_sat_path = false
    if AI_Scheduling then
        print("Building chronological CP-SAT event path, then verifying with Supcon......")
        dofile(script_path .. "direct_cp_sat_path.lua")
        Build_direct_CP_SAT_path()
        Verify_direct_CP_SAT_path()
        return
    end
    print("Simulation......")
    Prepare_generators()
    Circle()
end
