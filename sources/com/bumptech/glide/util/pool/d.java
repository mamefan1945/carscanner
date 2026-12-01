package com.bumptech.glide.util.pool;

import android.util.Log;
import defpackage.fc1;
import defpackage.gc1;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class d implements fc1 {
    public final FactoryPools.Factory a;
    public final FactoryPools.Resetter b;
    public final gc1 c;

    public d(gc1 gc1Var, FactoryPools.Factory factory, FactoryPools.Resetter resetter) {
        this.c = gc1Var;
        this.a = factory;
        this.b = resetter;
    }

    @Override // defpackage.fc1
    public final boolean a(Object obj) {
        if (obj instanceof FactoryPools.Poolable) {
            ((FactoryPools.Poolable) obj).g().a(true);
        }
        this.b.a(obj);
        return this.c.a(obj);
    }

    @Override // defpackage.fc1
    public final Object b() {
        Object objB = this.c.b();
        if (objB == null) {
            objB = this.a.a();
            if (Log.isLoggable("FactoryPools", 2)) {
                Log.v("FactoryPools", "Created new " + objB.getClass());
            }
        }
        if (objB instanceof FactoryPools.Poolable) {
            ((FactoryPools.Poolable) objB).g().a(false);
        }
        return objB;
    }
}
