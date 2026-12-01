package javax.annotation.meta;

/* JADX WARN: Failed to restore enum class, 'enum' modifier and super class removed */
/* JADX WARN: Unknown enum class pattern. Please report as an issue! */
/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public final class When {
    public static final When ALWAYS;
    public static final When MAYBE;
    public static final When NEVER;
    public static final When UNKNOWN;
    public static final /* synthetic */ When[] a;

    static {
        When when = new When("ALWAYS", 0);
        ALWAYS = when;
        When when2 = new When("UNKNOWN", 1);
        UNKNOWN = when2;
        When when3 = new When("MAYBE", 2);
        MAYBE = when3;
        When when4 = new When("NEVER", 3);
        NEVER = when4;
        a = new When[]{when, when2, when3, when4};
    }

    public static When valueOf(String str) {
        return (When) Enum.valueOf(When.class, str);
    }

    public static When[] values() {
        return (When[]) a.clone();
    }
}
