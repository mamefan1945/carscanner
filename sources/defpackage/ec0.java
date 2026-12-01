package defpackage;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class ec0 implements Comparable {
    public final int a;
    public final int b;
    public final String c;
    public final String d;

    public ec0(int i, String str, String str2, int i2) {
        str.getClass();
        str2.getClass();
        this.a = i;
        this.b = i2;
        this.c = str;
        this.d = str2;
    }

    @Override // java.lang.Comparable
    public final int compareTo(Object obj) {
        ec0 ec0Var = (ec0) obj;
        ec0Var.getClass();
        int i = this.a - ec0Var.a;
        return i == 0 ? this.b - ec0Var.b : i;
    }
}
