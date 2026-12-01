package com.bumptech.glide.load.model;

import defpackage.e11;
import defpackage.f11;
import java.util.Queue;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public class ModelCache<A, B> {
    public final e11 a;

    public ModelCache(long j) {
        this.a = new e11(j);
    }

    public void clear() {
        this.a.clearMemory();
    }

    public B get(A a, int i, int i2) {
        f11 f11VarA = f11.a(i, i2, a);
        B b = (B) this.a.get(f11VarA);
        Queue queue = f11.d;
        synchronized (queue) {
            queue.offer(f11VarA);
        }
        return b;
    }

    public void put(A a, int i, int i2, B b) {
        this.a.put(f11.a(i, i2, a), b);
    }

    public ModelCache() {
        this(250L);
    }
}
