package defpackage;

import java.util.HashSet;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class c2 {
    public final HashSet a;
    public final HashSet b;
    public final HashSet c;
    public int d;
    public boolean e;
    public byte f;
    public boolean g;
    public boolean h;
    public boolean i;
    public boolean j;
    public zj k;

    public c2(d2 d2Var) {
        HashSet hashSet = new HashSet();
        this.a = hashSet;
        HashSet hashSet2 = new HashSet();
        this.b = hashSet2;
        HashSet hashSet3 = new HashSet();
        this.c = hashSet3;
        this.d = Integer.MAX_VALUE;
        this.e = false;
        this.j = false;
        zj zjVar = zj.CONSERVATIVE;
        this.d = d2Var.a;
        this.e = d2Var.b;
        this.f = d2Var.c;
        this.k = d2Var.h;
        hashSet.addAll(d2Var.i);
        hashSet2.addAll(d2Var.j);
        hashSet3.addAll(d2Var.k);
        this.g = d2Var.d;
        this.h = d2Var.e;
        this.i = d2Var.f;
        this.j = d2Var.g;
    }

    public c2() {
        this.a = new HashSet();
        this.b = new HashSet();
        this.c = new HashSet();
        this.d = Integer.MAX_VALUE;
        this.e = false;
        this.j = false;
        this.k = zj.UNCONSTRAINED;
    }
}
