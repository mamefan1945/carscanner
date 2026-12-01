package com.bumptech.glide.util;

import defpackage.ib;
import defpackage.qv1;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class CachedHashCodeArrayMap<K, V> extends ib {
    public int g;

    public CachedHashCodeArrayMap() {
        super(0);
    }

    @Override // defpackage.qv1, java.util.Map
    public final void clear() {
        this.g = 0;
        super.clear();
    }

    @Override // defpackage.qv1
    public final Object g(int i) {
        this.g = 0;
        return super.g(i);
    }

    @Override // defpackage.qv1, java.util.Map
    public final int hashCode() {
        int i = this.g;
        if (i != 0) {
            return i;
        }
        int iHashCode = super.hashCode();
        this.g = iHashCode;
        return iHashCode;
    }

    @Override // defpackage.qv1, java.util.Map
    public V put(K k, V v) {
        this.g = 0;
        return (V) super.put(k, v);
    }

    @Override // defpackage.qv1
    public void putAll(qv1 qv1Var) {
        this.g = 0;
        super.putAll(qv1Var);
    }

    @Override // defpackage.qv1
    public V setValueAt(int i, V v) {
        this.g = 0;
        return (V) super.setValueAt(i, v);
    }
}
