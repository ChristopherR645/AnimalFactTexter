-- Seed script for the Facts table (AnimalFactTexter).
-- 75 facts: 15 per category.
-- Safe to run more than once: a fact is only inserted if its exact text is not already there.
-- Run it against the sqldb-animalfacts database.
-- Spot-check the facts before relying on them. Add your own rows following the same pattern.

INSERT INTO [Facts] ([Text], [Category])
SELECT v.[Text], v.[Category]
FROM (VALUES
    -- Mammals (15)
    (N'Wombats produce cube-shaped poop.', N'Mammals'),
    (N'Sea otters hold hands while they sleep so they do not drift apart.', N'Mammals'),
    (N'Giraffes have seven neck bones, the same number as humans.', N'Mammals'),
    (N'A group of porcupines is called a prickle.', N'Mammals'),
    (N'Koalas have fingerprints that are very similar to human fingerprints.', N'Mammals'),
    (N'Elephants can recognize themselves in a mirror.', N'Mammals'),
    (N'Bats are the only mammals capable of true, sustained flight.', N'Mammals'),
    (N'The skin of a polar bear is black underneath its white-looking fur.', N'Mammals'),
    (N'Platypuses glow under ultraviolet light.', N'Mammals'),
    (N'Cows form close friendships and show more stress when separated from a friend.', N'Mammals'),
    (N'Dolphins sleep with only half of their brain at a time.', N'Mammals'),
    (N'A newborn kangaroo, called a joey, is roughly the size of a jellybean.', N'Mammals'),
    (N'Sloths move so slowly that algae can grow in their fur.', N'Mammals'),
    (N'Elephants are pregnant for about 22 months, the longest of any land mammal.', N'Mammals'),
    (N'Pangolins are the only mammals covered in scales.', N'Mammals'),

    -- Birds (15)
    (N'Crows can recognize individual human faces.', N'Birds'),
    (N'Hummingbirds can fly backward, something almost no other bird can do.', N'Birds'),
    (N'A group of flamingos is called a flamboyance.', N'Birds'),
    (N'Owls can rotate their heads about 270 degrees.', N'Birds'),
    (N'Some penguins offer pebbles to their mates as courtship gifts.', N'Birds'),
    (N'The Arctic tern migrates from the Arctic to Antarctica and back every year.', N'Birds'),
    (N'The tongue of a woodpecker wraps around the back of its skull.', N'Birds'),
    (N'The eye of an ostrich is larger than its brain.', N'Birds'),
    (N'A bar-tailed godwit once flew over 13,000 kilometers without stopping.', N'Birds'),
    (N'Frigatebirds can sleep in short bursts while flying over the ocean.', N'Birds'),
    (N'Peregrine falcons dive at over 200 miles per hour, making them the fastest animals on Earth.', N'Birds'),
    (N'A female kiwi lays an egg that can weigh up to about a fifth of her own body weight.', N'Birds'),
    (N'The heart of a hummingbird can beat more than 1,000 times a minute.', N'Birds'),
    (N'Emperor penguins can dive deeper than 500 meters.', N'Birds'),
    (N'Owls cannot move their eyes in their sockets, so they turn their whole heads instead.', N'Birds'),

    -- Ocean life (15)
    (N'Octopuses have three hearts and blue blood.', N'Ocean'),
    (N'Starfish have no brain and no true blood.', N'Ocean'),
    (N'The heart of a shrimp is located in its head.', N'Ocean'),
    (N'Jellyfish have no brain, no heart, and no bones.', N'Ocean'),
    (N'Male seahorses carry the eggs and give birth to the babies.', N'Ocean'),
    (N'The blue whale is the largest animal known to have ever lived.', N'Ocean'),
    (N'Mantis shrimp have one of the fastest strikes in the animal kingdom.', N'Ocean'),
    (N'Each bottlenose dolphin develops its own signature whistle, much like a name.', N'Ocean'),
    (N'Clownfish are born male, and the dominant one in a group can become female.', N'Ocean'),
    (N'The jellyfish Turritopsis dohrnii can revert to an earlier stage of its life.', N'Ocean'),
    (N'Sharks have existed for longer than trees have.', N'Ocean'),
    (N'Sea stars can regrow lost arms.', N'Ocean'),
    (N'The tusk of a narwhal is actually a very long tooth.', N'Ocean'),
    (N'Pufferfish inflate their bodies by swallowing water.', N'Ocean'),
    (N'Male humpback whales sing long, complex songs.', N'Ocean'),

    -- Insects and spiders (15)
    (N'Honeybees tell each other where to find flowers by doing a waggle dance.', N'Insects and Spiders'),
    (N'Butterflies taste with their feet.', N'Insects and Spiders'),
    (N'Ants have no lungs and breathe through tiny holes in their bodies.', N'Insects and Spiders'),
    (N'Fleas can jump more than 100 times their own body length.', N'Insects and Spiders'),
    (N'Dragonflies can see in almost every direction at once.', N'Insects and Spiders'),
    (N'Firefly light produces almost no heat, which is why it is called cold light.', N'Insects and Spiders'),
    (N'A cockroach can live for about a week without its head.', N'Insects and Spiders'),
    (N'Monarch butterflies migrate up to 3,000 miles to spend winter in Mexico.', N'Insects and Spiders'),
    (N'Some spiders travel long distances through the air on strands of silk.', N'Insects and Spiders'),
    (N'A honeybee makes only about one-twelfth of a teaspoon of honey in its lifetime.', N'Insects and Spiders'),
    (N'Praying mantises can turn their heads about 180 degrees.', N'Insects and Spiders'),
    (N'Ants can carry objects many times their own body weight.', N'Insects and Spiders'),
    (N'Only female mosquitoes bite.', N'Insects and Spiders'),
    (N'Grasshoppers have ears on the sides of their abdomens.', N'Insects and Spiders'),
    (N'Periodical cicadas spend 13 or 17 years underground before emerging.', N'Insects and Spiders'),

    -- Reptiles and amphibians (15)
    (N'Crocodiles cannot stick out their tongues.', N'Reptiles and Amphibians'),
    (N'Some chameleons have tongues longer than their own bodies.', N'Reptiles and Amphibians'),
    (N'Wood frogs can freeze solid in winter and thaw back to life in spring.', N'Reptiles and Amphibians'),
    (N'The shell of a turtle is part of its skeleton, fused to its spine and ribs.', N'Reptiles and Amphibians'),
    (N'Snakes use their forked tongues to pick up scent particles from the air.', N'Reptiles and Amphibians'),
    (N'Axolotls can regrow lost limbs and even parts of their hearts and brains.', N'Reptiles and Amphibians'),
    (N'Geckos climb smooth walls using millions of tiny hairs on their toes.', N'Reptiles and Amphibians'),
    (N'The temperature of the nest decides whether alligator eggs hatch as males or females.', N'Reptiles and Amphibians'),
    (N'Poison dart frogs get their toxins from the insects they eat.', N'Reptiles and Amphibians'),
    (N'Sea turtles often return to the beach where they hatched to lay their own eggs.', N'Reptiles and Amphibians'),
    (N'Chameleons can move each of their eyes independently.', N'Reptiles and Amphibians'),
    (N'The Komodo dragon is the largest living lizard.', N'Reptiles and Amphibians'),
    (N'Many lizards can drop their tails to escape a predator and then grow a new one.', N'Reptiles and Amphibians'),
    (N'Giant tortoises can live for more than 100 years.', N'Reptiles and Amphibians'),
    (N'Snakes do not unhinge their jaws; stretchy ligaments let them swallow large prey.', N'Reptiles and Amphibians')
) AS v([Text], [Category])
WHERE NOT EXISTS (SELECT 1 FROM [Facts] f WHERE f.[Text] = v.[Text]);

-- Check the result (expect 15 per category, 75 total):
-- SELECT [Category], COUNT(*) AS FactCount FROM [Facts] GROUP BY [Category];
-- SELECT COUNT(*) AS TotalFacts FROM [Facts];
