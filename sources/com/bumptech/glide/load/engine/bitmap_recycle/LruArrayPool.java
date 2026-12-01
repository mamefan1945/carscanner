package com.bumptech.glide.load.engine.bitmap_recycle;

import android.util.Log;
import com.bumptech.glide.util.Preconditions;
import defpackage.jj1;
import defpackage.ya;
import java.util.HashMap;
import java.util.NavigableMap;
import java.util.TreeMap;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class LruArrayPool implements ArrayPool {
    public final a a;
    public final c b;
    public final HashMap c;
    public final HashMap d;
    public final int e;
    public int f;

    public LruArrayPool() {
        this.a = new a();
        this.b = new c((byte) 0);
        this.c = new HashMap();
        this.d = new HashMap();
        this.e = 4194304;
    }

    public final void a(int i, Class cls) {
        NavigableMap navigableMapE = e(cls);
        Integer num = (Integer) navigableMapE.get(Integer.valueOf(i));
        if (num != null) {
            if (num.intValue() == 1) {
                navigableMapE.remove(Integer.valueOf(i));
                return;
            } else {
                navigableMapE.put(Integer.valueOf(i), Integer.valueOf(num.intValue() - 1));
                return;
            }
        }
        throw new NullPointerException("Tried to decrement empty size, size: " + i + ", this: " + this);
    }

    public final void b(int i) {
        while (this.f > i) {
            Object objC = this.a.c();
            Preconditions.checkNotNull(objC);
            ya yaVarC = c(objC.getClass());
            this.f -= yaVarC.getElementSizeInBytes() * yaVarC.getArrayLength(objC);
            a(yaVarC.getArrayLength(objC), objC.getClass());
            if (Log.isLoggable(yaVarC.getTag(), 2)) {
                Log.v(yaVarC.getTag(), "evicted: " + yaVarC.getArrayLength(objC));
            }
        }
    }

    public final ya c(Class cls) {
        ya byteArrayAdapter;
        HashMap map = this.d;
        ya yaVar = (ya) map.get(cls);
        if (yaVar != null) {
            return yaVar;
        }
        if (cls.equals(int[].class)) {
            byteArrayAdapter = new IntegerArrayAdapter();
        } else {
            if (!cls.equals(byte[].class)) {
                jj1.h("No array pool found for: ".concat(cls.getSimpleName()));
                return null;
            }
            byteArrayAdapter = new ByteArrayAdapter();
        }
        map.put(cls, byteArrayAdapter);
        return byteArrayAdapter;
    }

    @Override // com.bumptech.glide.load.engine.bitmap_recycle.ArrayPool
    public synchronized void clearMemory() {
        b(0);
    }

    public final Object d(b bVar, Class cls) {
        ya yaVarC = c(cls);
        Object objA = this.a.a(bVar);
        if (objA != null) {
            this.f -= yaVarC.getElementSizeInBytes() * yaVarC.getArrayLength(objA);
            a(yaVarC.getArrayLength(objA), cls);
        }
        if (objA != null) {
            return objA;
        }
        if (Log.isLoggable(yaVarC.getTag(), 2)) {
            Log.v(yaVarC.getTag(), "Allocated " + bVar.b + " bytes");
        }
        return yaVarC.newArray(bVar.b);
    }

    public final NavigableMap e(Class cls) {
        HashMap map = this.c;
        NavigableMap navigableMap = (NavigableMap) map.get(cls);
        if (navigableMap != null) {
            return navigableMap;
        }
        TreeMap treeMap = new TreeMap();
        map.put(cls, treeMap);
        return treeMap;
    }

    @Override // com.bumptech.glide.load.engine.bitmap_recycle.ArrayPool
    public synchronized <T> T get(int i, Class<T> cls) {
        b bVar;
        int i2;
        try {
            Integer num = (Integer) e(cls).ceilingKey(Integer.valueOf(i));
            boolean z = num != null && ((i2 = this.f) == 0 || this.e / i2 >= 2 || num.intValue() <= i * 8);
            c cVar = this.b;
            if (z) {
                int iIntValue = num.intValue();
                Poolable poolableA = (Poolable) cVar.a.poll();
                if (poolableA == null) {
                    poolableA = cVar.a();
                }
                bVar = (b) poolableA;
                bVar.b = iIntValue;
                bVar.c = cls;
            } else {
                Poolable poolableA2 = (Poolable) cVar.a.poll();
                if (poolableA2 == null) {
                    poolableA2 = cVar.a();
                }
                bVar = (b) poolableA2;
                bVar.b = i;
                bVar.c = cls;
            }
        } catch (Throwable th) {
            throw th;
        }
        return (T) d(bVar, cls);
    }

    @Override // com.bumptech.glide.load.engine.bitmap_recycle.ArrayPool
    public synchronized <T> T getExact(int i, Class<T> cls) {
        b bVar;
        c cVar = this.b;
        Poolable poolableA = (Poolable) cVar.a.poll();
        if (poolableA == null) {
            poolableA = cVar.a();
        }
        bVar = (b) poolableA;
        bVar.b = i;
        bVar.c = cls;
        return (T) d(bVar, cls);
    }

    @Override // com.bumptech.glide.load.engine.bitmap_recycle.ArrayPool
    public synchronized <T> void put(T t) {
        Class<?> cls = t.getClass();
        ya yaVarC = c(cls);
        int arrayLength = yaVarC.getArrayLength(t);
        int elementSizeInBytes = yaVarC.getElementSizeInBytes() * arrayLength;
        if (elementSizeInBytes <= this.e / 2) {
            c cVar = this.b;
            Poolable poolableA = (Poolable) cVar.a.poll();
            if (poolableA == null) {
                poolableA = cVar.a();
            }
            b bVar = (b) poolableA;
            bVar.b = arrayLength;
            bVar.c = cls;
            this.a.b(bVar, t);
            NavigableMap navigableMapE = e(cls);
            Integer num = (Integer) navigableMapE.get(Integer.valueOf(bVar.b));
            Integer numValueOf = Integer.valueOf(bVar.b);
            int iIntValue = 1;
            if (num != null) {
                iIntValue = 1 + num.intValue();
            }
            navigableMapE.put(numValueOf, Integer.valueOf(iIntValue));
            this.f += elementSizeInBytes;
            b(this.e);
        }
    }

    @Override // com.bumptech.glide.load.engine.bitmap_recycle.ArrayPool
    public synchronized void trimMemory(int i) {
        try {
            if (i >= 40) {
                clearMemory();
            } else if (i >= 20 || i == 15) {
                b(this.e / 2);
            }
        } catch (Throwable th) {
            throw th;
        }
    }

    public LruArrayPool(int i) {
        this.a = new a();
        this.b = new c((byte) 0);
        this.c = new HashMap();
        this.d = new HashMap();
        this.e = i;
    }

    @Deprecated
    public <T> void put(T t, Class<T> cls) {
        put(t);
    }
}
