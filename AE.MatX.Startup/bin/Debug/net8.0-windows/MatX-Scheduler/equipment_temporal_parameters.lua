AI_Scheduling = true


Multi_device_run_in_sequence = false -- for BoE


Robot_depos_mutex_bool = false -- false: only ues one at a time.
Micro_anneal_bool = false      -- true 8 false 16


equipment_temporal_parameters = {

    device_temporal_parameters = {
        drop_tips_time                = 7,
        get_tips_times                = {
            [1] = 10,
            [2] = 13,
            [4] = 20,
            [8] = 55
        },

        put_glass_in_cooler_time      = 5,    -- ???

        put_glass_in_VCD_time         = 16,
        put_glass_in_annealer_time_II = 8,
    },
    process_temporal_parameters = {
        ind_air_purge_time = {
            { 8, 6, 8, 6, 8, 6, 8, 6 },
            { 8, 6, 8, 6, 8, 6, 8, 6 },
            { 8, 6, 8, 6, 8, 6, 8, 6 },
            { 8, 6, 8, 6, 8, 6, 8, 6 }
        },

        ind_aspirate_time = {
            { 9, 8, 9, 9, 8, 8, 9, 9 },
            { 8, 8, 9, 9, 9, 8, 8, 8 },
            { 9, 8, 8, 9, 9, 8, 8, 8 },
            { 8, 8, 8, 8, 8, 8, 8, 9 }
        },


        ind_dispense_time = {
            { 9, 9, 9, 9, 9, 9, 9, 9 },
            { 9, 9, 9, 9, 9, 9, 9, 9 },
            { 9, 9, 9, 9, 9, 9, 9, 9 },
            { 9, 9, 9, 9, 9, 9, 9, 9 }
        },


        ind_aspirate_time_II = {
            { 9, 8, 9, 9, 8, 8, 9, 9 },
            { 8, 8, 9, 9, 9, 8, 8, 8 },
            { 9, 8, 8, 9, 9, 8, 8, 8 },
            { 8, 8, 8, 8, 8, 8, 8, 9 }
        },




        ind_dispense_time_II = {
            { 9, 9, 9, 9, 9, 9, 9, 9 },
            { 9, 9, 9, 9, 9, 9, 9, 9 },
            { 9, 9, 9, 9, 9, 9, 9, 9 },
            { 9, 9, 9, 9, 9, 9, 9, 9 }
        },



        ind_put_glass_in_coater_time = {
            { 15, 15, 15, 15, 15, 15, 15, 15 },
            { 15, 15, 15, 15, 15, 15, 15, 15 },
            { 15, 15, 15, 15, 15, 15, 15, 15 },
            { 15, 15, 15, 15, 15, 15, 15, 15 }
        },

        ind_put_glass_in_annealer_time = { -- 默认从VCD进入

            { 12, 13, 12, 13, 12, 13, 12, 12 },
            { 12, 13, 12, 13, 12, 13, 12, 13 },
            { 11, 16, 11, 16, 11, 16, 11, 15 },
            { 11, 14, 11, 14, 11, 14, 11, 15 },
        },

        ind_put_glass_in_carrier_time = { -- 默认从annealer进入

            { 14, 13, 13, 12, 11, 12, 11, 12 },
            { 14, 13, 13, 12, 11, 12, 11, 12 },
            { 14, 13, 13, 12, 11, 12, 11, 12 },
            { 14, 13, 13, 12, 11, 12, 11, 12 }
        },

        ind_film_time = { 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, }, -- 用的时候取最后level个值。

        ind_prepare_zone_to_wait_zone_time = { 9, 9, 9, 9 },
        ind_exit_wait_zone = { 7, 7, 7, 7 },
        ind_exit_film_zone_time = { 6, 6, 6, 6 },
        -- below are backups


        ind_wait_zone_to_film_zone_time    = { 15, 15, 15, 15 },
        ind_wait_zone_to_transit_zone_time = { 7, 7, 7, 7 }, -- 实际调用时，取代上一行对应位置的值。

        ind_film_zone_to_transit_zone_time = { 6, 6, 6, 6 },
        ind_film_zone_to_wait_zone_time    = { 7, 7, 7, 7 },


        ind_put_glass_from_coater_to_annealer_time = {

            { 13, 13, 13, 13, 13, 13, 13, 13 },
            { 13, 13, 13, 13, 13, 13, 13, 13 },
            { 13, 13, 13, 13, 13, 13, 13, 13 },
            { 13, 13, 13, 13, 13, 13, 13, 13 }
        },

        ind_put_glass_from_coater_to_carrier_time = {
            { 8, 8, 8, 8, 8, 8, 8, 8 },
            { 8, 8, 8, 8, 8, 8, 8, 8 },
            { 8, 8, 8, 8, 8, 8, 8, 8 },
            { 8, 8, 8, 8, 8, 8, 8, 8 },
        },

        ind_put_glass_from_VCD_to_carrier_time = {
            { 8, 8, 8, 8, 8, 8, 8, 8 },
            { 8, 8, 8, 8, 8, 8, 8, 8 },
            { 8, 8, 8, 8, 8, 8, 8, 8 },
            { 8, 8, 8, 8, 8, 8, 8, 8 },
        },
    }


}
