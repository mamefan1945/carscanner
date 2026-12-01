package defpackage;

import com.bumptech.glide.load.DataSource;
import com.bumptech.glide.load.engine.Engine;
import com.bumptech.glide.load.engine.GlideException;
import com.bumptech.glide.load.engine.Resource;
import com.bumptech.glide.load.engine.executor.GlideExecutor;
import com.bumptech.glide.request.ResourceCallback;
import com.bumptech.glide.util.Executors;
import com.bumptech.glide.util.Preconditions;
import com.bumptech.glide.util.pool.FactoryPools;
import com.bumptech.glide.util.pool.StateVerifier;
import java.util.ArrayList;
import java.util.HashMap;
import java.util.concurrent.Executor;
import java.util.concurrent.atomic.AtomicInteger;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class y50 implements FactoryPools.Poolable {
    public final c60 c;
    public final fc1 d;
    public final z50 e;
    public final GlideExecutor f;
    public final GlideExecutor g;
    public final GlideExecutor h;
    public final GlideExecutor i;
    public a60 k;
    public boolean l;
    public boolean m;
    public boolean n;
    public boolean o;
    public Resource p;
    public DataSource q;
    public boolean r;
    public GlideException s;
    public boolean t;
    public d60 u;
    public ow v;
    public volatile boolean w;
    public boolean x;
    public final x50 a = new x50(new ArrayList(2));
    public final StateVerifier b = StateVerifier.newInstance();
    public final AtomicInteger j = new AtomicInteger();

    public y50(GlideExecutor glideExecutor, GlideExecutor glideExecutor2, GlideExecutor glideExecutor3, GlideExecutor glideExecutor4, Engine engine, Engine engine2, fc1 fc1Var) {
        this.f = glideExecutor;
        this.g = glideExecutor2;
        this.h = glideExecutor3;
        this.i = glideExecutor4;
        this.e = engine;
        this.c = engine2;
        this.d = fc1Var;
    }

    public final synchronized void a(ResourceCallback resourceCallback, Executor executor) {
        try {
            this.b.throwIfRecycled();
            this.a.a.add(new w50(resourceCallback, executor));
            if (this.r) {
                d(1);
                executor.execute(new v50(this, resourceCallback, (byte) 1));
            } else if (this.t) {
                d(1);
                executor.execute(new v50(this, resourceCallback, (byte) 0));
            } else {
                Preconditions.checkArgument(!this.w, "Cannot add callbacks to a cancelled EngineJob");
            }
        } catch (Throwable th) {
            throw th;
        }
    }

    public final void b() {
        if (e()) {
            return;
        }
        this.w = true;
        ow owVar = this.v;
        owVar.E = true;
        zv zvVar = owVar.C;
        if (zvVar != null) {
            zvVar.cancel();
        }
        z50 z50Var = this.e;
        a60 a60Var = this.k;
        Engine engine = (Engine) z50Var;
        synchronized (engine) {
            rn0 rn0Var = engine.a;
            HashMap map = this.o ? rn0Var.b : rn0Var.a;
            if (this == map.get(a60Var)) {
                map.remove(a60Var);
            }
        }
    }

    public final void c() {
        d60 d60Var;
        synchronized (this) {
            try {
                this.b.throwIfRecycled();
                Preconditions.checkArgument(e(), "Not yet complete!");
                int iDecrementAndGet = this.j.decrementAndGet();
                Preconditions.checkArgument(iDecrementAndGet >= 0, "Can't decrement below 0");
                if (iDecrementAndGet == 0) {
                    d60Var = this.u;
                    i();
                } else {
                    d60Var = null;
                }
            } catch (Throwable th) {
                throw th;
            }
        }
        if (d60Var != null) {
            d60Var.b();
        }
    }

    public final synchronized void d(int i) {
        d60 d60Var;
        Preconditions.checkArgument(e(), "Not yet complete!");
        if (this.j.getAndAdd(i) == 0 && (d60Var = this.u) != null) {
            d60Var.a();
        }
    }

    public final boolean e() {
        return this.t || this.r || this.w;
    }

    public final void f() {
        synchronized (this) {
            try {
                this.b.throwIfRecycled();
                if (this.w) {
                    i();
                    return;
                }
                if (this.a.a.isEmpty()) {
                    throw new IllegalStateException("Received an exception without any callbacks to notify");
                }
                if (this.t) {
                    throw new IllegalStateException("Already failed once");
                }
                this.t = true;
                a60 a60Var = this.k;
                ArrayList arrayList = new ArrayList(this.a.a);
                d(arrayList.size() + 1);
                ((Engine) this.e).c(this, a60Var, null);
                int size = arrayList.size();
                int i = 0;
                while (i < size) {
                    Object obj = arrayList.get(i);
                    i++;
                    w50 w50Var = (w50) obj;
                    w50Var.b.execute(new v50(this, w50Var.a, (byte) 0));
                }
                c();
            } catch (Throwable th) {
                throw th;
            }
        }
    }

    @Override // com.bumptech.glide.util.pool.FactoryPools.Poolable
    public final StateVerifier g() {
        return this.b;
    }

    public final void h() {
        synchronized (this) {
            try {
                this.b.throwIfRecycled();
                if (this.w) {
                    this.p.recycle();
                    i();
                    return;
                }
                if (this.a.a.isEmpty()) {
                    throw new IllegalStateException("Received a resource without any callbacks to notify");
                }
                if (this.r) {
                    throw new IllegalStateException("Already have resource");
                }
                this.u = new d60(this.p, this.l, true, this.k, this.c);
                this.r = true;
                ArrayList arrayList = new ArrayList(this.a.a);
                d(arrayList.size() + 1);
                ((Engine) this.e).c(this, this.k, this.u);
                int size = arrayList.size();
                int i = 0;
                while (i < size) {
                    Object obj = arrayList.get(i);
                    i++;
                    w50 w50Var = (w50) obj;
                    w50Var.b.execute(new v50(this, w50Var.a, (byte) 1));
                }
                c();
            } catch (Throwable th) {
                throw th;
            }
        }
    }

    public final synchronized void i() {
        if (this.k == null) {
            throw new IllegalArgumentException();
        }
        this.a.a.clear();
        this.k = null;
        this.u = null;
        this.p = null;
        this.t = false;
        this.w = false;
        this.r = false;
        this.x = false;
        this.v.p();
        this.v = null;
        this.s = null;
        this.q = null;
        this.d.a(this);
    }

    public final synchronized void j(ResourceCallback resourceCallback) {
        try {
            this.b.throwIfRecycled();
            this.a.a.remove(new w50(resourceCallback, Executors.directExecutor()));
            if (this.a.a.isEmpty()) {
                b();
                if (this.r || this.t) {
                    if (this.j.get() == 0) {
                        i();
                    }
                }
            }
        } catch (Throwable th) {
            throw th;
        }
    }

    public final synchronized void k(ow owVar) {
        GlideExecutor glideExecutor;
        this.v = owVar;
        nw nwVarK = owVar.k(nw.INITIALIZE);
        if (nwVarK == nw.RESOURCE_CACHE || nwVarK == nw.DATA_CACHE) {
            glideExecutor = this.f;
        } else if (this.m) {
            glideExecutor = this.h;
        } else {
            glideExecutor = this.n ? this.i : this.g;
        }
        glideExecutor.execute(owVar);
    }
}
