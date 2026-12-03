lathe-menu-title = Lathe Menu
lathe-menu-queue = Queue
lathe-menu-server-list = Server list
lathe-menu-sync = Sync
lathe-menu-search-designs = Search designs
lathe-menu-category-all = All
lathe-menu-search-filter = Filter:
lathe-menu-amount = Amount:
lathe-menu-recipe-count = { $count ->
    [1] {$count} Recipe
    *[other] {$count} Recipes
}
lathe-menu-reagent-slot-examine = It has a slot for a beaker on the side.
lathe-reagent-dispense-no-container = Liquid pours out of {THE($name)} onto the floor!
lathe-menu-result-reagent-display = {$reagent} ({$amount}u)
lathe-menu-material-display = {$material} ({$amount})
lathe-menu-tooltip-display = {$amount} of {$material}
lathe-menu-description-display = [italic]{$description}[/italic]
lathe-menu-material-amount = { $amount ->
    [1] {NATURALFIXED($amount, 2)} {$unit}
    *[other] {NATURALFIXED($amount, 2)} {MAKEPLURAL($unit)}
}
lathe-menu-material-amount-missing = { $amount ->
    [1] {NATURALFIXED($amount, 2)} {$unit} of {$material} ([color=red]{NATURALFIXED($missingAmount, 2)} {$unit} missing[/color])
    *[other] {NATURALFIXED($amount, 2)} {MAKEPLURAL($unit)} of {$material} ([color=red]{NATURALFIXED($missingAmount, 2)} {MAKEPLURAL($unit)} missing[/color])
}
lathe-menu-no-materials-message = No materials loaded.
lathe-menu-silo-linked-message = Silo Linked
lathe-menu-fabricating-message = Fabricating...
lathe-menu-materials-title = Materials
lathe-menu-queue-title = Build Queue
lathe-menu-delete-fabricating-tooltip = Cancel printing the current item.
lathe-menu-delete-item-tooltip = Cancel printing this batch.
lathe-menu-move-up-tooltip = Move this batch ahead in the queue.
lathe-menu-move-down-tooltip = Move this batch back in the queue.
lathe-menu-item-single = {$index}. {$name}
lathe-menu-item-batch = {$index}. {$name} ({$printed}/{$total})

lathe-menu-uniform-mode-recipes = Recipes
lathe-menu-uniform-mode-customize = Designer
lathe-menu-uniform-top = Top
lathe-menu-uniform-top-style = Style
lathe-menu-uniform-top-pattern = Pattern
lathe-menu-uniform-top-color = Color
lathe-menu-uniform-top-pattern-color = Pattern color
lathe-menu-uniform-bottom = Bottom
lathe-menu-uniform-bottom-style = Style
lathe-menu-uniform-bottom-color = Color
lathe-menu-uniform-print = Print
lathe-menu-uniform-save-slot = Save
lathe-menu-uniform-load-slot = Load
lathe-menu-uniform-style-none = No top
lathe-menu-uniform-style-sleeveless = Sleeveless
lathe-menu-uniform-style-standard = Sleeves
lathe-menu-uniform-style-bra = Bra
lathe-menu-uniform-style-shirt = Shirt
lathe-menu-uniform-style-pants = Pants
lathe-menu-uniform-style-shorts = Shorts
lathe-menu-uniform-style-skirt = Skirt
lathe-menu-uniform-style-long-skirt = Long skirt
lathe-menu-uniform-pattern-none = Plain
lathe-menu-uniform-pattern = Pattern {$number}
