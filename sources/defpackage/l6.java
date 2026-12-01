package defpackage;

import java.util.List;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class l6 implements Comparable {
    public static final k6 Companion = new k6();
    public static final l6 d = new l6(y40.INSTANCE, Integer.MAX_VALUE, Integer.MAX_VALUE);
    public final List a;
    public final int b;
    public final int c;

    public l6(List list, int i, int i2) {
        list.getClass();
        this.a = list;
        this.b = i;
        this.c = i2;
    }

    @Override // java.lang.Comparable
    public final int compareTo(Object obj) {
        l6 l6Var = (l6) obj;
        l6Var.getClass();
        int iH = im0.h(this.c, l6Var.c);
        return iH != 0 ? iH : im0.h(this.b, l6Var.b);
    }
}
