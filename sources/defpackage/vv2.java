package defpackage;

import java.util.HashSet;
import java.util.Set;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class vv2 implements bz0 {
    public final Set a;
    public final boolean b;
    public final int c;
    public final boolean d;

    public vv2(HashSet hashSet, boolean z, int i, boolean z2) {
        this.a = hashSet;
        this.b = z;
        this.c = i;
        this.d = z2;
    }

    @Override // defpackage.bz0
    public final int a() {
        return this.c;
    }

    @Override // defpackage.bz0
    public final boolean b() {
        return this.d;
    }

    @Override // defpackage.bz0
    public final boolean c() {
        return this.b;
    }

    @Override // defpackage.bz0
    public final Set d() {
        return this.a;
    }
}
