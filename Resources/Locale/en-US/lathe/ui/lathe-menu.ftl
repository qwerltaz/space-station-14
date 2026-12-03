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

lathe-menu-uniform-sleeveless-pattern-1 = Suspenders
lathe-menu-uniform-sleeveless-pattern-2 = Heart
lathe-menu-uniform-sleeveless-pattern-3 = V-collar
lathe-menu-uniform-sleeveless-pattern-4 = Mini suspenders
lathe-menu-uniform-sleeveless-pattern-5 = Armipts
lathe-menu-uniform-sleeveless-pattern-6 = Double-breasted
lathe-menu-uniform-sleeveless-pattern-7 = V-collar and buttons
lathe-menu-uniform-sleeveless-pattern-8 = Worker
lathe-menu-uniform-sleeveless-pattern-9 = Chevron
lathe-menu-uniform-sleeveless-pattern-10 = Epaulette

lathe-menu-uniform-sleeves-pattern-1 = Horizontal stripes
lathe-menu-uniform-sleeves-pattern-2 = Vertical stripes
lathe-menu-uniform-sleeves-pattern-3 = Chevron
lathe-menu-uniform-sleeves-pattern-4 = Split color
lathe-menu-uniform-sleeves-pattern-5 = V-collar
lathe-menu-uniform-sleeves-pattern-6 = V-collar Zipper
lathe-menu-uniform-sleeves-pattern-7 = Raglan piping
lathe-menu-uniform-sleeves-pattern-8 = Crosshair
lathe-menu-uniform-sleeves-pattern-9 = Polka dots

lathe-menu-uniform-bra-pattern-1 = Twin stripes
lathe-menu-uniform-bra-pattern-2 = Neck contour
lathe-menu-uniform-bra-pattern-3 = Vertical stripes
lathe-menu-uniform-bra-pattern-4 = Horizontal stripes
lathe-menu-uniform-bra-pattern-5 = Stars

lathe-menu-uniform-shirt-pattern-1 = Flowers
lathe-menu-uniform-shirt-pattern-2 = Horizontal stripes
lathe-menu-uniform-shirt-pattern-3 = Stars
