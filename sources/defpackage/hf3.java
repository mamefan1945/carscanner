package defpackage;

import java.util.concurrent.atomic.AtomicReferenceFieldUpdater;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class hf3 extends wm3 {
    public final AtomicReferenceFieldUpdater l;
    public final AtomicReferenceFieldUpdater m;
    public final AtomicReferenceFieldUpdater n;
    public final AtomicReferenceFieldUpdater o;
    public final AtomicReferenceFieldUpdater p;

    public hf3(AtomicReferenceFieldUpdater atomicReferenceFieldUpdater, AtomicReferenceFieldUpdater atomicReferenceFieldUpdater2, AtomicReferenceFieldUpdater atomicReferenceFieldUpdater3, AtomicReferenceFieldUpdater atomicReferenceFieldUpdater4, AtomicReferenceFieldUpdater atomicReferenceFieldUpdater5) {
        this.l = atomicReferenceFieldUpdater;
        this.m = atomicReferenceFieldUpdater2;
        this.n = atomicReferenceFieldUpdater3;
        this.o = atomicReferenceFieldUpdater4;
        this.p = atomicReferenceFieldUpdater5;
    }

    @Override // defpackage.wm3
    public final void o(nh3 nh3Var, nh3 nh3Var2) {
        this.m.lazySet(nh3Var, nh3Var2);
    }

    @Override // defpackage.wm3
    public final void q(nh3 nh3Var, Thread thread) {
        this.l.lazySet(nh3Var, thread);
    }

    @Override // defpackage.wm3
    public final boolean r(pi3 pi3Var, ed3 ed3Var, ed3 ed3Var2) {
        return e03.K(this.o, pi3Var, ed3Var, ed3Var2);
    }

    @Override // defpackage.wm3
    public final boolean t(pi3 pi3Var, Object obj, Object obj2) {
        return e03.K(this.p, pi3Var, obj, obj2);
    }

    @Override // defpackage.wm3
    public final boolean u(pi3 pi3Var, nh3 nh3Var, nh3 nh3Var2) {
        return e03.K(this.n, pi3Var, nh3Var, nh3Var2);
    }
}
