package defpackage;

import java.util.List;
import java.util.RandomAccess;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public final class x extends y implements RandomAccess {
    public final y a;
    public final int b;
    public final int c;

    public x(y yVar, int i, int i2) {
        this.a = yVar;
        this.b = i;
        u uVar = y.Companion;
        int iD = yVar.d();
        uVar.getClass();
        u.c(i, i2, iD);
        this.c = i2 - i;
    }

    @Override // defpackage.j
    public final int d() {
        return this.c;
    }

    @Override // java.util.List
    public final Object get(int i) {
        y.Companion.getClass();
        u.a(i, this.c);
        return this.a.get(this.b + i);
    }

    @Override // defpackage.y, java.util.List
    public final List subList(int i, int i2) {
        y.Companion.getClass();
        u.c(i, i2, this.c);
        int i3 = this.b;
        return new x(this.a, i + i3, i3 + i2);
    }
}
