process_parameters = {


Prepare_zone_in_use = 5,  -- max 5， need to use Rolling_Schedulling and use transit zone to reverse the carriers.

    basic_assignments = {

        dynamic_coating_bool = false, --  default false. If true, follow the order of air_purge, aspirate, coat, dispense, and coat_fn.


        coater_1_first = true,
        cooler_1_first = true,         -- need to revise find_device_id_use_order later ???
        VCD_1_first = true,
        annealer_1_first = true,       --   default true, define when anneal_twice is true.

        cooling_bool = false, --  冷台，default false ???
        VCD_bool = false,
        anneal_bool = true,
        anneal_twice = false,


        glass_skip = false,              --   default false -- only available while coat and/or anneal
        glasses_for_operation = {       -- appear togher with "glass_skip" numbers could not be in order.
            -- { 1, 2, 4, 6},   -- Level 5
            { 2, 3, 4, 6, 8 },          -- Level 4
         -- Level 3
              -- Level 2
            { 1, 4 }                    -- Level 1 若全跳，则{}
        },

        antisolvent = false, --  default false

        -- below are not used for BoE
        air_quench_in_coat = false -- Air Quenching,  default false  气萃
    },

    device_configure_parameters = {
        coater_in_use = 1,
        VCD_in_use = 1,

        num_of_glass = 32, -- actual number of glasses need to handle
        carrier_level = 4, -- level of carriers

        pip_in_use = 8,
        tip_style_ul = 200,   -- could be 50, 200, or 1000
        liquid_zone = 2,      -- could be 1, 2, or 3
        tip_style_ul_II = 50, -- could be 50, 200, or 1000
        liquid_zone_II = 3,   -- could be 1, 2, or 3

        ind_liquid_volume = {
            { 0, 0, 0, 0, 0, 0, 0, 0 },
            { 0, 0, 0, 0, 0, 0, 0, 0 },
            { 0, 0, 0, 0, 0, 0, 0, 0 },
            { 0, 0, 0, 0, 0, 0, 0, 0 },
            { 0, 0, 0, 0, 0, 0, 0, 0 },
            { 0, 0, 0, 0, 0, 0, 0, 0 },
            { 0, 0, 0, 0, 0, 0, 0, 0 },
            { 0, 0, 0, 0, 0, 0, 0, 0 },
            { 110, 110, 110, 110, 110, 110, 110, 110 },
            { 110, 110, 110, 110, 110, 110, 110, 110 },
            { 110, 110, 110, 110, 110, 110, 110, 110 },
            { 110, 110, 110, 110, 110, 110, 110, 110 }
        },
        ind_liquid_volume_II = {
            { 0, 0, 0, 0, 0, 0, 0, 0 },
            { 0, 0, 0, 0, 0, 0, 0, 0 },
            { 0, 0, 0, 0, 0, 0, 0, 0 },
            { 0, 0, 0, 0, 0, 0, 0, 0 },
            { 0, 0, 0, 0, 0, 0, 0, 0 },
            { 0, 0, 0, 0, 0, 0, 0, 0 },
            { 0, 0, 0, 0, 0, 0, 0, 0 },
            { 0, 0, 0, 0, 0, 0, 0, 0 },
            { 200, 200, 200, 200, 200, 200, 200, 200 },
            { 200, 200, 200, 200, 200, 200, 200, 200 },
            { 200, 200, 200, 200, 200, 200, 200, 200 },
            { 200, 200, 200, 200, 200, 200, 200, 200 }
        },

        get_tip_period = 2,   -- could be 1 2 4 8.       --  default 2
        get_tip_period_II = 2 -- normally choose 2 for two coaters                 --  default -1 when not second_drop
    },

    process_temporal_parameters = {
        ind_wait_time = {
            { 0, 0, 0, 0, 0, 0, 0, 0 },
            { 0, 0, 0, 0, 0, 0, 0, 0 },
            { 0, 0, 0, 0, 0, 0, 0, 0 },
            { 0, 0, 0, 0, 0, 0, 0, 0 },
            { 0, 0, 0, 0, 0, 0, 0, 0 },
            { 0, 0, 0, 0, 0, 0, 0, 0 },
            { 0, 0, 0, 0, 0, 0, 0, 0 },
            { 0, 0, 0, 0, 0, 0, 0, 0 },
            { 0, 0, 0, 0, 0, 0, 0, 0 },
            { 0, 0, 0, 0, 0, 0, 0, 0 },
            { 0, 0, 0, 0, 0, 0, 0, 0 },
            { 0, 0, 0, 0, 0, 0, 0, 0 }
        },

        ind_coat_time = {
            { 0, 0, 0, 0, 0, 0, 0, 0 },
            { 0, 0, 0, 0, 0, 0, 0, 0 },
            { 0, 0, 0, 0, 0, 0, 0, 0 },
            { 0, 0, 0, 0, 0, 0, 0, 0 },
            { 0, 0, 0, 0, 0, 0, 0, 0 },
            { 0, 0, 0, 0, 0, 0, 0, 0 },
            { 0, 0, 0, 0, 0, 0, 0, 0 },
            { 0, 0, 0, 0, 0, 0, 0, 0 },
            { 12, 12, 12, 12, 12, 12, 12, 12 },
            { 12, 12, 12, 12, 12, 12, 12, 12 },
            { 12, 12, 12, 12, 12, 12, 12, 12 },
            { 12, 12, 12, 12, 12, 12, 12, 12 }
        },

        ind_VCD_time = {
            { 0, 0, 0, 0, 0, 0, 0, 0 },
            { 0, 0, 0, 0, 0, 0, 0, 0 },
            { 0, 0, 0, 0, 0, 0, 0, 0 },
            { 0, 0, 0, 0, 0, 0, 0, 0 },
            { 0, 0, 0, 0, 0, 0, 0, 0 },
            { 0, 0, 0, 0, 0, 0, 0, 0 },
            { 0, 0, 0, 0, 0, 0, 0, 0 },
            { 0, 0, 0, 0, 0, 0, 0, 0 },
            { 30, 30, 30, 30, 30, 30, 30, 30 },
            { 30, 30, 30, 30, 30, 30, 30, 30 },
            { 30, 30, 30, 30, 30, 30, 30, 30 },
            { 30, 30, 30, 30, 30, 30, 30, 30 }
        },

        ind_anneal_time = {
            { 0, 0, 0, 0, 0, 0, 0, 0 },
            { 0, 0, 0, 0, 0, 0, 0, 0 },
            { 0, 0, 0, 0, 0, 0, 0, 0 },
            { 0, 0, 0, 0, 0, 0, 0, 0 },
            { 0, 0, 0, 0, 0, 0, 0, 0 },
            { 0, 0, 0, 0, 0, 0, 0, 0 },
            { 0, 0, 0, 0, 0, 0, 0, 0 },
            { 0, 0, 0, 0, 0, 0, 0, 0 },
            { 120, 120, 120, 120, 120, 120, 120, 120 },
            { 120, 120, 120, 120, 120, 120, 120, 120 },
            { 120, 120, 120, 120, 120, 120, 120, 120 },
            { 120, 120, 120, 120, 120, 120, 120, 120 }
        },

        ind_anneal_time_II = {
            { 0, 0, 0, 0, 0, 0, 0, 0 },
            { 0, 0, 0, 0, 0, 0, 0, 0 },
            { 0, 0, 0, 0, 0, 0, 0, 0 },
            { 0, 0, 0, 0, 0, 0, 0, 0 },
            { 0, 0, 0, 0, 0, 0, 0, 0 },
            { 0, 0, 0, 0, 0, 0, 0, 0 },
            { 0, 0, 0, 0, 0, 0, 0, 0 },
            { 0, 0, 0, 0, 0, 0, 0, 0 },
            { 0, 0, 0, 0, 0, 0, 0, 0 },
            { 0, 0, 0, 0, 0, 0, 0, 0 },
            { 0, 0, 0, 0, 0, 0, 0, 0 },
            { 0, 0, 0, 0, 0, 0, 0, 0 }
        },

        ind_antisolvent_at_coat_time = {
            { 0, 0, 0, 0, 0, 0, 0, 0 },
            { 0, 0, 0, 0, 0, 0, 0, 0 },
            { 0, 0, 0, 0, 0, 0, 0, 0 },
            { 0, 0, 0, 0, 0, 0, 0, 0 },
            { 0, 0, 0, 0, 0, 0, 0, 0 },
            { 0, 0, 0, 0, 0, 0, 0, 0 },
            { 0, 0, 0, 0, 0, 0, 0, 0 },
            { 0, 0, 0, 0, 0, 0, 0, 0 },
            { 0, 0, 0, 0, 0, 0, 0, 0 },
            { 0, 0, 0, 0, 0, 0, 0, 0 },
            { 0, 0, 0, 0, 0, 0, 0, 0 },
            { 0, 0, 0, 0, 0, 0, 0, 0 }
        },

        ind_air_quench_at_coat_time = {
            { 30, 30, 30, 30, 30, 30, 30, 30 },
            { 30, 30, 30, 30, 30, 30, 30, 30 },
             { 30, 30, 30, 30, 30, 30, 30, 30 },
            { 30, 30, 30, 30, 30, 30, 30, 30 },
        },

        ind_air_purge_time_II = {
            { 5, 5, 5, 5, 5, 5, 5, 5 },  
            { 5, 5, 5, 5, 5, 5, 5, 5 },   
            { 5, 5, 5, 5, 5, 5, 5, 5 }, -- Level 2
            { 5, 5, 5, 5, 5, 5, 5, 5 }  -- Level 1   （所有table） 可以不满，因为它最后装载。其他层必须满载
        },

        ind_cooling_time = {                    -- ???
            { 25, 25, 25, 25, 25, 25, 25, 25 }, -- Level 4
            { 25, 25, 25, 25, 25, 25, 25, 25 }, -- Level 3
            { 25, 25, 25, 25, 25, 25, 25, 25 }, -- Level 2
            { 25, 25, 25, 25, 25, 25, 25, 25 }  -- Level 1   （所有table） 可以不满，因为它最后装载。其他层必须满载
        }
    }

}
