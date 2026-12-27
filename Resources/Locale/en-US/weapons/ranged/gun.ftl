
gun-selected-mode-examine = Current selected fire mode is [color={$color}]{$mode}[/color].
gun-fire-rate-examine = Fire rate is [color={$color}]{$fireRate}[/color] per second.
gun-selector-verb = Change to {$mode}
gun-selected-mode = You switch to {$mode}.
gun-disabled = You can't use guns!
gun-set-fire-mode-examine = Set to [color=yellow]{$mode}[/color].
gun-set-fire-mode-popup = You set the fire mode to {$mode}.
gun-magazine-whitelist-fail = That won't fit into the gun!
gun-magazine-fired-empty = {CAPITALIZE(THE($gun))} has no ammo left!

# SelectiveFire
gun-SemiAuto = semi-auto
gun-Burst = burst
gun-FullAuto = full-auto

# BallisticAmmoProvider
gun-ballistic-cycle = Cycle
gun-ballistic-cycled-base = You cycle the {$gun}
gun-ballistic-cycled = { gun-ballistic-cycled-base }.
gun-ballistic-cycled-empty = { gun-ballistic-cycled-base } (empty).
gun-ballistic-transfer-invalid = {CAPITALIZE(THE($ammoEntity))} won't fit inside {THE($targetEntity)}!
gun-ballistic-transfer-empty = {CAPITALIZE(THE($entity))} is empty.
gun-ballistic-transfer-target-full = {CAPITALIZE(THE($entity))} is already fully loaded.

# CartridgeAmmo
gun-cartridge-spent = It is [color=red]spent[/color].
gun-cartridge-unspent = It is [color=lime]not spent[/color].

# BatteryAmmoProvider
gun-battery-examine = It has enough charge for [color={$color}]{$count}[/color] shots.

# CartridgeAmmoProvider
gun-chamber-bolt-ammo = Gun not bolted
gun-chamber-bolt = The bolt is [color={$color}]{$bolt}[/color].
gun-chamber-bolt-closed = You close the bolt of {THE($gun)}.
gun-chamber-bolt-opened = You open the bolt of {THE($gun)}.

gun-chamber-bolt-close = Close bolt
gun-chamber-bolt-open = Open bolt
gun-chamber-bolt-closed-state = open
gun-chamber-bolt-open-state = closed
gun-chamber-rack = Rack

# MagazineAmmoProvider
gun-magazine-examine = It has [color={$color}]{$count}[/color] shots remaining.

# RevolverAmmoProvider
gun-revolver-empty = Empty revolver
gun-revolver-full = {CAPITALIZE(THE($gun))} is already full!
gun-revolver-insert = You load {THE($gun)} with {THE($ammo)}.
gun-revolver-spin = Spin revolver
gun-revolver-spun = You spin {THE($gun)}.
gun-speedloader-empty = {CAPITALIZE(THE($speedloader))} is empty!

# GunSpreadModifier
examine-gun-spread-modifier-reduction = The spread has been reduced by [color=yellow]{$percentage}%[/color].
examine-gun-spread-modifier-increase = The spread has been increased by [color=yellow]{$percentage}%[/color].

gun-access-locked = The {$target} is access locked!
gun-toggle-on = {CAPITALIZE(THE($target))} turns on.
gun-toggle-off = {CAPITALIZE(THE($target))} turns off.
gun-not-anchored = The {$target} isn't anchored to the ground!
gun-network-ammo-examine = Current projectile type is [color=yellow]{$ammo}[/color].
