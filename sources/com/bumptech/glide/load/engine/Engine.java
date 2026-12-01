package com.bumptech.glide.load.engine;

import android.util.Log;
import com.bumptech.glide.GlideContext;
import com.bumptech.glide.Priority;
import com.bumptech.glide.load.DataSource;
import com.bumptech.glide.load.Key;
import com.bumptech.glide.load.Options;
import com.bumptech.glide.load.Transformation;
import com.bumptech.glide.load.engine.cache.DiskCache;
import com.bumptech.glide.load.engine.cache.MemoryCache;
import com.bumptech.glide.load.engine.executor.GlideExecutor;
import com.bumptech.glide.request.ResourceCallback;
import com.bumptech.glide.util.Executors;
import com.bumptech.glide.util.LogTime;
import com.bumptech.glide.util.Preconditions;
import defpackage.a60;
import defpackage.b2;
import defpackage.b60;
import defpackage.c60;
import defpackage.d60;
import defpackage.hw;
import defpackage.i2;
import defpackage.il1;
import defpackage.j2;
import defpackage.jj1;
import defpackage.kw;
import defpackage.mw;
import defpackage.ow;
import defpackage.q50;
import defpackage.rn0;
import defpackage.s50;
import defpackage.t50;
import defpackage.y50;
import defpackage.z50;
import java.util.HashMap;
import java.util.Map;
import java.util.concurrent.Executor;
import java.util.concurrent.ExecutorService;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public class Engine implements z50, MemoryCache.ResourceRemovedListener, c60 {
    public static final boolean i = Log.isLoggable("Engine", 2);
    public final rn0 a;
    public final b60 b;
    public final MemoryCache c;
    public final s50 d;
    public final il1 e;
    public final t50 f;
    public final q50 g;
    public final j2 h;

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public class LoadStatus {
        public final y50 a;
        public final ResourceCallback b;

        public LoadStatus(ResourceCallback resourceCallback, y50 y50Var) {
            this.b = resourceCallback;
            this.a = y50Var;
        }

        public void cancel() {
            synchronized (Engine.this) {
                this.a.j(this.b);
            }
        }
    }

    public Engine(MemoryCache memoryCache, DiskCache.Factory factory, GlideExecutor glideExecutor, GlideExecutor glideExecutor2, GlideExecutor glideExecutor3, GlideExecutor glideExecutor4, rn0 rn0Var, b60 b60Var, j2 j2Var, s50 s50Var, q50 q50Var, il1 il1Var, boolean z) {
        this.c = memoryCache;
        t50 t50Var = new t50(factory);
        this.f = t50Var;
        j2 j2Var2 = j2Var == null ? new j2(z) : j2Var;
        this.h = j2Var2;
        synchronized (this) {
            synchronized (j2Var2) {
                j2Var2.e = this;
            }
        }
        this.b = b60Var == null ? new b60() : b60Var;
        this.a = rn0Var == null ? new rn0() : rn0Var;
        this.d = s50Var == null ? new s50(glideExecutor, glideExecutor2, glideExecutor3, glideExecutor4, this, this) : s50Var;
        this.g = q50Var == null ? new q50(t50Var) : q50Var;
        this.e = il1Var == null ? new il1() : il1Var;
        memoryCache.setResourceRemovedListener(this);
    }

    public static void b(String str, long j, a60 a60Var) {
        StringBuilder sbU = b2.u(str, " in ");
        sbU.append(LogTime.getElapsedMillis(j));
        sbU.append("ms, key: ");
        sbU.append(a60Var);
        Log.v("Engine", sbU.toString());
    }

    /* JADX WARN: Multi-variable type inference failed */
    public final d60 a(a60 a60Var, boolean z, long j) {
        d60 d60Var;
        Engine engine;
        a60 a60Var2;
        d60 d60Var2;
        if (z) {
            j2 j2Var = this.h;
            synchronized (j2Var) {
                i2 i2Var = (i2) j2Var.c.get(a60Var);
                if (i2Var == null) {
                    d60Var = null;
                } else {
                    d60Var = (d60) i2Var.get();
                    if (d60Var == null) {
                        j2Var.b(i2Var);
                    }
                }
            }
            if (d60Var != null) {
                d60Var.a();
            }
            if (d60Var != null) {
                if (i) {
                    b("Loaded resource from active resources", j, a60Var);
                }
                return d60Var;
            }
            Resource resourceRemove = this.c.remove(a60Var);
            if (resourceRemove == null) {
                engine = this;
                a60Var2 = a60Var;
                d60Var2 = null;
            } else if (resourceRemove instanceof d60) {
                d60Var2 = (d60) resourceRemove;
                engine = this;
                a60Var2 = a60Var;
            } else {
                engine = this;
                a60Var2 = a60Var;
                d60Var2 = new d60(resourceRemove, true, true, a60Var2, engine);
            }
            if (d60Var2 != null) {
                d60Var2.a();
                engine.h.a(a60Var2, d60Var2);
            }
            if (d60Var2 != null) {
                if (i) {
                    b("Loaded resource from cache", j, a60Var2);
                }
                return d60Var2;
            }
        }
        return null;
    }

    public final synchronized void c(y50 y50Var, a60 a60Var, d60 d60Var) {
        if (d60Var != null) {
            try {
                if (d60Var.a) {
                    this.h.a(a60Var, d60Var);
                }
            } catch (Throwable th) {
                throw th;
            }
        }
        rn0 rn0Var = this.a;
        HashMap map = y50Var.o ? rn0Var.b : rn0Var.a;
        if (y50Var == map.get(a60Var)) {
            map.remove(a60Var);
        }
    }

    public void clearDiskCache() {
        this.f.a().clear();
    }

    public final void d(Key key, d60 d60Var) {
        j2 j2Var = this.h;
        synchronized (j2Var) {
            i2 i2Var = (i2) j2Var.c.remove(key);
            if (i2Var != null) {
                i2Var.c = null;
                i2Var.clear();
            }
        }
        if (d60Var.a) {
            this.c.put(key, d60Var);
        } else {
            this.e.a(d60Var, false);
        }
    }

    public final LoadStatus e(GlideContext glideContext, Object obj, Key key, int i2, int i3, Class cls, Class cls2, Priority priority, DiskCacheStrategy diskCacheStrategy, Map map, boolean z, boolean z2, Options options, boolean z3, boolean z4, boolean z5, boolean z6, ResourceCallback resourceCallback, Executor executor, a60 a60Var, long j) {
        rn0 rn0Var = this.a;
        y50 y50Var = (y50) (z6 ? rn0Var.b : rn0Var.a).get(a60Var);
        if (y50Var != null) {
            y50Var.a(resourceCallback, executor);
            if (i) {
                b("Added to existing load", j, a60Var);
            }
            return new LoadStatus(resourceCallback, y50Var);
        }
        y50 y50Var2 = (y50) Preconditions.checkNotNull((y50) this.d.g.b());
        synchronized (y50Var2) {
            y50Var2.k = a60Var;
            y50Var2.l = z3;
            y50Var2.m = z4;
            y50Var2.n = z5;
            y50Var2.o = z6;
        }
        q50 q50Var = this.g;
        ow owVar = (ow) Preconditions.checkNotNull((ow) q50Var.b.b());
        int i4 = q50Var.c;
        q50Var.c = i4 + 1;
        hw hwVar = owVar.a;
        kw kwVar = owVar.d;
        hwVar.c = glideContext;
        hwVar.d = obj;
        hwVar.n = key;
        hwVar.e = i2;
        hwVar.f = i3;
        hwVar.p = diskCacheStrategy;
        hwVar.g = cls;
        hwVar.h = kwVar;
        hwVar.k = cls2;
        hwVar.o = priority;
        hwVar.i = options;
        hwVar.j = map;
        hwVar.q = z;
        hwVar.r = z2;
        owVar.h = glideContext;
        owVar.i = key;
        owVar.j = priority;
        owVar.k = a60Var;
        owVar.l = i2;
        owVar.m = i3;
        owVar.n = diskCacheStrategy;
        owVar.u = z6;
        owVar.o = options;
        owVar.p = y50Var2;
        owVar.q = i4;
        owVar.s = mw.INITIALIZE;
        owVar.v = obj;
        rn0 rn0Var2 = this.a;
        rn0Var2.getClass();
        (y50Var2.o ? rn0Var2.b : rn0Var2.a).put(a60Var, y50Var2);
        y50Var2.a(resourceCallback, executor);
        y50Var2.k(owVar);
        if (i) {
            b("Started new load", j, a60Var);
        }
        return new LoadStatus(resourceCallback, y50Var2);
    }

    public <R> LoadStatus load(GlideContext glideContext, Object obj, Key key, int i2, int i3, Class<?> cls, Class<R> cls2, Priority priority, DiskCacheStrategy diskCacheStrategy, Map<Class<?>, Transformation<?>> map, boolean z, boolean z2, Options options, boolean z3, boolean z4, boolean z5, boolean z6, ResourceCallback resourceCallback, Executor executor) {
        long logTime = i ? LogTime.getLogTime() : 0L;
        this.b.getClass();
        a60 a60Var = new a60(obj, key, i2, i3, map, cls, cls2, options);
        synchronized (this) {
            try {
                d60 d60VarA = a(a60Var, z3, logTime);
                if (d60VarA == null) {
                    return e(glideContext, obj, key, i2, i3, cls, cls2, priority, diskCacheStrategy, map, z, z2, options, z3, z4, z5, z6, resourceCallback, executor, a60Var, logTime);
                }
                resourceCallback.onResourceReady(d60VarA, DataSource.MEMORY_CACHE, false);
                return null;
            } catch (Throwable th) {
                throw th;
            }
        }
    }

    @Override // com.bumptech.glide.load.engine.cache.MemoryCache.ResourceRemovedListener
    public void onResourceRemoved(Resource<?> resource) {
        this.e.a(resource, true);
    }

    public void release(Resource<?> resource) {
        if (resource instanceof d60) {
            ((d60) resource).b();
        } else {
            jj1.h("Cannot release anything but an EngineResource");
        }
    }

    public void shutdown() {
        s50 s50Var = this.d;
        Executors.shutdownAndAwaitTermination(s50Var.a);
        Executors.shutdownAndAwaitTermination(s50Var.b);
        Executors.shutdownAndAwaitTermination(s50Var.c);
        Executors.shutdownAndAwaitTermination(s50Var.d);
        t50 t50Var = this.f;
        synchronized (t50Var) {
            if (t50Var.b != null) {
                t50Var.b.clear();
            }
        }
        j2 j2Var = this.h;
        j2Var.f = true;
        ExecutorService executorService = j2Var.b;
        if (b2.A(executorService)) {
            Executors.shutdownAndAwaitTermination(executorService);
        }
    }

    public Engine(MemoryCache memoryCache, DiskCache.Factory factory, GlideExecutor glideExecutor, GlideExecutor glideExecutor2, GlideExecutor glideExecutor3, GlideExecutor glideExecutor4, boolean z) {
        this(memoryCache, factory, glideExecutor, glideExecutor2, glideExecutor3, glideExecutor4, null, null, null, null, null, null, z);
    }
}
