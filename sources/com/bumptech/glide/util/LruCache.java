package com.bumptech.glide.util;

import defpackage.qf;
import defpackage.uu0;
import java.util.Iterator;
import java.util.LinkedHashMap;
import java.util.Map;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public class LruCache<T, Y> {
    public final LinkedHashMap a = new LinkedHashMap(100, 0.75f, true);
    public final long b;
    public long c;
    public long d;

    public LruCache(long j) {
        this.b = j;
        this.c = j;
    }

    public void clearMemory() {
        trimToSize(0L);
    }

    public synchronized boolean contains(T t) {
        return this.a.containsKey(t);
    }

    public synchronized Y get(T t) {
        uu0 uu0Var;
        uu0Var = (uu0) this.a.get(t);
        return uu0Var != null ? (Y) uu0Var.a : null;
    }

    public synchronized int getCount() {
        return this.a.size();
    }

    public synchronized long getCurrentSize() {
        return this.d;
    }

    public synchronized long getMaxSize() {
        return this.c;
    }

    public int getSize(Y y) {
        return 1;
    }

    /* JADX WARN: Multi-variable type inference failed */
    public synchronized Y put(T t, Y y) {
        int size = getSize(y);
        long j = size;
        Y y2 = null;
        if (j >= this.c) {
            onItemEvicted(t, y);
            return null;
        }
        if (y != null) {
            this.d += j;
        }
        uu0 uu0Var = (uu0) this.a.put(t, y == null ? null : new uu0(size, y));
        if (uu0Var != null) {
            this.d -= (long) uu0Var.b;
            if (!uu0Var.a.equals(y)) {
                onItemEvicted(t, uu0Var.a);
            }
        }
        trimToSize(this.c);
        if (uu0Var != null) {
            y2 = (Y) uu0Var.a;
        }
        return y2;
    }

    public synchronized Y remove(T t) {
        uu0 uu0Var = (uu0) this.a.remove(t);
        if (uu0Var == null) {
            return null;
        }
        this.d -= (long) uu0Var.b;
        return (Y) uu0Var.a;
    }

    public synchronized void setSizeMultiplier(float f) {
        try {
            if (f < qf.HUE_RED) {
                throw new IllegalArgumentException("Multiplier must be >= 0");
            }
            long jRound = Math.round(this.b * f);
            this.c = jRound;
            trimToSize(jRound);
        } catch (Throwable th) {
            throw th;
        }
    }

    /* JADX WARN: Multi-variable type inference failed */
    public synchronized void trimToSize(long j) {
        while (this.d > j) {
            Iterator it = this.a.entrySet().iterator();
            Map.Entry entry = (Map.Entry) it.next();
            uu0 uu0Var = (uu0) entry.getValue();
            this.d -= (long) uu0Var.b;
            Object key = entry.getKey();
            it.remove();
            onItemEvicted(key, uu0Var.a);
        }
    }

    public void onItemEvicted(T t, Y y) {
    }
}
