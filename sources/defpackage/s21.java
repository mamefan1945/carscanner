package defpackage;

import java.io.Serializable;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class s21 extends r91 implements Serializable {
    public static final s21 b = new s21(0);
    public static final s21 c = new s21(1);
    public final /* synthetic */ byte a;

    public /* synthetic */ s21(byte b2) {
        this.a = b2;
    }

    @Override // java.util.Comparator
    public final int compare(Object obj, Object obj2) {
        switch (this.a) {
            case 0:
                Comparable comparable = (Comparable) obj;
                Comparable comparable2 = (Comparable) obj2;
                comparable.getClass();
                comparable2.getClass();
                return comparable.compareTo(comparable2);
            default:
                ri1 ri1Var = (ri1) obj;
                ri1 ri1Var2 = (ri1) obj2;
                return np.a.a(ri1Var.a, ri1Var2.a).a(ri1Var.b, ri1Var2.b).b();
        }
    }

    public String toString() {
        switch (this.a) {
            case 0:
                return "Ordering.natural()";
            default:
                return super.toString();
        }
    }
}
