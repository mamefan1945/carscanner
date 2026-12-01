package androidx.work.impl.model;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class Dependency {
    public final String a;
    public final String b;

    public Dependency(String str, String str2) {
        str.getClass();
        str2.getClass();
        this.a = str;
        this.b = str2;
    }

    public final String getPrerequisiteId() {
        return this.b;
    }

    public final String getWorkSpecId() {
        return this.a;
    }
}
