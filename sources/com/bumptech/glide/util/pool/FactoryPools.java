package com.bumptech.glide.util.pool;

import defpackage.fc1;
import defpackage.gc1;
import defpackage.hc1;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class FactoryPools {
    public static final a a = new a();

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public interface Factory<T> {
        Object a();
    }

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public interface Poolable {
        StateVerifier g();
    }

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public interface Resetter<T> {
        void a(Object obj);
    }

    private FactoryPools() {
    }

    public static <T extends Poolable> fc1 simple(int i, Factory<T> factory) {
        return new d(new gc1(i), factory, a);
    }

    public static <T extends Poolable> fc1 threadSafe(int i, Factory<T> factory) {
        return new d(new hc1(i), factory, a);
    }

    public static <T> fc1 threadSafeList(int i) {
        return new d(new hc1(i), new b(), new c());
    }

    public static <T extends Poolable> fc1 threadSafe(int i, Factory<T> factory, Resetter<T> resetter) {
        return new d(new hc1(i), factory, resetter);
    }

    public static <T> fc1 threadSafeList() {
        return threadSafeList(20);
    }
}
