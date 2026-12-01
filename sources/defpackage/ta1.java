package defpackage;

import androidx.core.app.Person;
import java.util.Objects;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class ta1 {
    public static final ta1 INSTANCE = new ta1();

    public static final boolean a(Person person, Person person2) {
        if (person == null && person2 == null) {
            return true;
        }
        if (person == null || person2 == null) {
            return false;
        }
        String key = person.getKey();
        String key2 = person2.getKey();
        if (key == null && key2 == null) {
            return im0.c(Objects.toString(person.getName()), Objects.toString(person2.getName())) && im0.c(person.getUri(), person2.getUri()) && person.isBot() == person2.isBot() && person.isImportant() == person2.isImportant();
        }
        return im0.c(key, key2);
    }

    public static final int b(Person person) {
        if (person == null) {
            return 0;
        }
        String key = person.getKey();
        return key != null ? key.hashCode() : Objects.hash(person.getName(), person.getUri(), Boolean.valueOf(person.isBot()), Boolean.valueOf(person.isImportant()));
    }
}
