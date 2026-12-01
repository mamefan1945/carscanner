package defpackage;

import android.os.Build;
import android.util.Log;
import com.bumptech.glide.GlideContext;
import com.bumptech.glide.Priority;
import com.bumptech.glide.load.DataSource;
import com.bumptech.glide.load.Key;
import com.bumptech.glide.load.Option;
import com.bumptech.glide.load.Options;
import com.bumptech.glide.load.data.DataFetcher;
import com.bumptech.glide.load.data.DataRewinder;
import com.bumptech.glide.load.engine.DiskCacheStrategy;
import com.bumptech.glide.load.engine.GlideException;
import com.bumptech.glide.load.engine.Initializable;
import com.bumptech.glide.load.engine.LoadPath;
import com.bumptech.glide.load.engine.Resource;
import com.bumptech.glide.load.engine.executor.GlideExecutor;
import com.bumptech.glide.load.resource.bitmap.Downsampler;
import com.bumptech.glide.util.LogTime;
import com.bumptech.glide.util.Preconditions;
import com.bumptech.glide.util.pool.FactoryPools;
import com.bumptech.glide.util.pool.GlideTrace;
import com.bumptech.glide.util.pool.StateVerifier;
import java.util.ArrayList;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class ow implements yv, Runnable, Comparable, FactoryPools.Poolable {
    public DataSource A;
    public DataFetcher B;
    public volatile zv C;
    public volatile boolean D;
    public volatile boolean E;
    public boolean F;
    public final kw d;
    public final fc1 e;
    public GlideContext h;
    public Key i;
    public Priority j;
    public a60 k;
    public int l;
    public int m;
    public DiskCacheStrategy n;
    public Options o;
    public y50 p;
    public int q;
    public nw r;
    public mw s;
    public long t;
    public boolean u;
    public Object v;
    public Thread w;
    public Key x;
    public Key y;
    public Object z;
    public final hw a = new hw();
    public final ArrayList b = new ArrayList();
    public final StateVerifier c = StateVerifier.newInstance();
    public final jw f = new jw();
    public final lw g = new lw();

    public ow(t50 t50Var, fc1 fc1Var) {
        this.d = t50Var;
        this.e = fc1Var;
    }

    @Override // defpackage.yv
    public final void b(Key key, Exception exc, DataFetcher dataFetcher, DataSource dataSource) {
        dataFetcher.cleanup();
        GlideException glideException = new GlideException("Fetching data failed", exc);
        Class dataClass = dataFetcher.getDataClass();
        glideException.b = key;
        glideException.c = dataSource;
        glideException.d = dataClass;
        this.b.add(glideException);
        if (Thread.currentThread() != this.w) {
            r(mw.SWITCH_TO_SOURCE_SERVICE);
        } else {
            s();
        }
    }

    @Override // java.lang.Comparable
    public final int compareTo(Object obj) {
        ow owVar = (ow) obj;
        int iOrdinal = this.j.ordinal() - owVar.j.ordinal();
        return iOrdinal == 0 ? this.q - owVar.q : iOrdinal;
    }

    @Override // defpackage.yv
    public final void e(Key key, Object obj, DataFetcher dataFetcher, DataSource dataSource, Key key2) {
        this.x = key;
        this.z = obj;
        this.B = dataFetcher;
        this.A = dataSource;
        this.y = key2;
        this.F = key != this.a.a().get(0);
        if (Thread.currentThread() != this.w) {
            r(mw.DECODE_DATA);
            return;
        }
        GlideTrace.beginSection("DecodeJob.decodeFromRetrievedData");
        try {
            i();
        } finally {
            GlideTrace.endSection();
        }
    }

    @Override // com.bumptech.glide.util.pool.FactoryPools.Poolable
    public final StateVerifier g() {
        return this.c;
    }

    public final Resource h(Object obj, DataSource dataSource) {
        Class<?> cls = obj.getClass();
        hw hwVar = this.a;
        LoadPath loadPath = hwVar.c.getRegistry().getLoadPath(cls, hwVar.g, hwVar.k);
        Options options = this.o;
        boolean z = false;
        if (Build.VERSION.SDK_INT >= 26) {
            boolean z2 = dataSource == DataSource.RESOURCE_DISK_CACHE || hwVar.r;
            Option<Boolean> option = Downsampler.ALLOW_HARDWARE_CONFIG;
            Boolean bool = (Boolean) options.get(option);
            if (bool == null || (bool.booleanValue() && !z2)) {
                options = new Options();
                options.putAll(this.o);
                options.set(option, Boolean.valueOf(z2));
            }
        }
        Options options2 = options;
        DataRewinder rewinder = this.h.getRegistry().getRewinder(obj);
        try {
            return loadPath.a(this.l, this.m, new g9(this, dataSource, (byte) 4, z), options2, rewinder);
        } finally {
            rewinder.cleanup();
        }
    }

    public final void i() {
        Resource resourceH;
        if (Log.isLoggable("DecodeJob", 2)) {
            l("Retrieved data", "data: " + this.z + ", cache key: " + this.x + ", fetcher: " + this.B, this.t);
        }
        bu0 bu0Var = null;
        try {
            DataFetcher dataFetcher = this.B;
            Object obj = this.z;
            DataSource dataSource = this.A;
            if (obj == null) {
                dataFetcher.cleanup();
                resourceH = null;
            } else {
                try {
                    long logTime = LogTime.getLogTime();
                    resourceH = h(obj, dataSource);
                    if (Log.isLoggable("DecodeJob", 2)) {
                        l("Decoded result " + resourceH, null, logTime);
                    }
                    dataFetcher.cleanup();
                } catch (Throwable th) {
                    dataFetcher.cleanup();
                    throw th;
                }
            }
        } catch (GlideException e) {
            Key key = this.y;
            DataSource dataSource2 = this.A;
            e.b = key;
            e.c = dataSource2;
            e.d = null;
            this.b.add(e);
            resourceH = null;
        }
        if (resourceH == null) {
            s();
            return;
        }
        DataSource dataSource3 = this.A;
        boolean z = this.F;
        GlideTrace.beginSection("DecodeJob.notifyEncodeAndRelease");
        try {
            if (resourceH instanceof Initializable) {
                ((Initializable) resourceH).initialize();
            }
            if (this.f.c != null) {
                bu0Var = (bu0) Preconditions.checkNotNull((bu0) bu0.e.b());
                bu0Var.d = false;
                bu0Var.c = true;
                bu0Var.b = resourceH;
                resourceH = bu0Var;
            }
            u();
            y50 y50Var = this.p;
            synchronized (y50Var) {
                y50Var.p = resourceH;
                y50Var.q = dataSource3;
                y50Var.x = z;
            }
            y50Var.h();
            this.r = nw.ENCODE;
            try {
                jw jwVar = this.f;
                if (jwVar.c != null) {
                    jwVar.a(this.d, this.o);
                }
                if (bu0Var != null) {
                    bu0Var.a();
                }
                n();
                GlideTrace.endSection();
            } catch (Throwable th2) {
                if (bu0Var != null) {
                    bu0Var.a();
                }
                throw th2;
            }
        } catch (Throwable th3) {
            GlideTrace.endSection();
            throw th3;
        }
    }

    public final zv j() {
        int i = iw.b[this.r.ordinal()];
        hw hwVar = this.a;
        if (i == 1) {
            return new bl1(hwVar, this);
        }
        if (i == 2) {
            return new vv(hwVar.a(), hwVar, this);
        }
        if (i == 3) {
            return new ow1(hwVar, this);
        }
        if (i == 4) {
            return null;
        }
        jj1.c(this.r, "Unrecognized stage: ");
        return null;
    }

    public final nw k(nw nwVar) {
        int i = iw.b[nwVar.ordinal()];
        if (i == 1) {
            return this.n.decodeCachedData() ? nw.DATA_CACHE : k(nw.DATA_CACHE);
        }
        if (i == 2) {
            return this.u ? nw.FINISHED : nw.SOURCE;
        }
        if (i == 3 || i == 4) {
            return nw.FINISHED;
        }
        if (i == 5) {
            return this.n.decodeCachedResource() ? nw.RESOURCE_CACHE : k(nw.RESOURCE_CACHE);
        }
        v20.k(nwVar, "Unrecognized stage: ");
        return null;
    }

    public final void l(String str, String str2, long j) {
        StringBuilder sbU = b2.u(str, " in ");
        sbU.append(LogTime.getElapsedMillis(j));
        sbU.append(", load key: ");
        sbU.append(this.k);
        sbU.append(str2 != null ? ", ".concat(str2) : "");
        sbU.append(", thread: ");
        sbU.append(Thread.currentThread().getName());
        Log.v("DecodeJob", sbU.toString());
    }

    public final void m() {
        u();
        GlideException glideException = new GlideException("Failed to load resource", new ArrayList(this.b));
        y50 y50Var = this.p;
        synchronized (y50Var) {
            y50Var.s = glideException;
        }
        y50Var.f();
        o();
    }

    public final void n() {
        boolean zA;
        lw lwVar = this.g;
        synchronized (lwVar) {
            lwVar.b = true;
            zA = lwVar.a();
        }
        if (zA) {
            q();
        }
    }

    public final void o() {
        boolean zA;
        lw lwVar = this.g;
        synchronized (lwVar) {
            lwVar.c = true;
            zA = lwVar.a();
        }
        if (zA) {
            q();
        }
    }

    public final void p() {
        boolean zA;
        lw lwVar = this.g;
        synchronized (lwVar) {
            lwVar.a = true;
            zA = lwVar.a();
        }
        if (zA) {
            q();
        }
    }

    public final void q() {
        lw lwVar = this.g;
        synchronized (lwVar) {
            lwVar.b = false;
            lwVar.a = false;
            lwVar.c = false;
        }
        jw jwVar = this.f;
        jwVar.a = null;
        jwVar.b = null;
        jwVar.c = null;
        hw hwVar = this.a;
        hwVar.c = null;
        hwVar.d = null;
        hwVar.n = null;
        hwVar.g = null;
        hwVar.k = null;
        hwVar.i = null;
        hwVar.o = null;
        hwVar.j = null;
        hwVar.p = null;
        hwVar.a.clear();
        hwVar.l = false;
        hwVar.b.clear();
        hwVar.m = false;
        this.D = false;
        this.h = null;
        this.i = null;
        this.o = null;
        this.j = null;
        this.k = null;
        this.p = null;
        this.r = null;
        this.C = null;
        this.w = null;
        this.x = null;
        this.z = null;
        this.A = null;
        this.B = null;
        this.t = 0L;
        this.E = false;
        this.v = null;
        this.b.clear();
        this.e.a(this);
    }

    public final void r(mw mwVar) {
        GlideExecutor glideExecutor;
        this.s = mwVar;
        y50 y50Var = this.p;
        if (y50Var.m) {
            glideExecutor = y50Var.h;
        } else {
            glideExecutor = y50Var.n ? y50Var.i : y50Var.g;
        }
        glideExecutor.execute(this);
    }

    @Override // java.lang.Runnable
    public final void run() {
        GlideTrace.beginSectionFormat("DecodeJob#run(reason=%s, model=%s)", this.s, this.v);
        DataFetcher dataFetcher = this.B;
        try {
            try {
                if (this.E) {
                    m();
                    if (dataFetcher != null) {
                        dataFetcher.cleanup();
                    }
                    GlideTrace.endSection();
                    return;
                }
                t();
                if (dataFetcher != null) {
                    dataFetcher.cleanup();
                }
                GlideTrace.endSection();
            } catch (vi e) {
                throw e;
            } catch (Throwable th) {
                if (Log.isLoggable("DecodeJob", 3)) {
                    Log.d("DecodeJob", "DecodeJob threw unexpectedly, isCancelled: " + this.E + ", stage: " + this.r, th);
                }
                if (this.r != nw.ENCODE) {
                    this.b.add(th);
                    m();
                }
                if (!this.E) {
                    throw th;
                }
                throw th;
            }
        } catch (Throwable th2) {
            if (dataFetcher != null) {
                dataFetcher.cleanup();
            }
            GlideTrace.endSection();
            throw th2;
        }
    }

    public final void s() {
        this.w = Thread.currentThread();
        this.t = LogTime.getLogTime();
        boolean zC = false;
        while (!this.E && this.C != null && !(zC = this.C.c())) {
            this.r = k(this.r);
            this.C = j();
            if (this.r == nw.SOURCE) {
                r(mw.SWITCH_TO_SOURCE_SERVICE);
                return;
            }
        }
        if ((this.r == nw.FINISHED || this.E) && !zC) {
            m();
        }
    }

    public final void t() {
        int i = iw.a[this.s.ordinal()];
        if (i == 1) {
            this.r = k(nw.INITIALIZE);
            this.C = j();
            s();
        } else if (i == 2) {
            s();
        } else if (i == 3) {
            i();
        } else {
            jj1.c(this.s, "Unrecognized run reason: ");
        }
    }

    public final void u() {
        Throwable th;
        this.c.throwIfRecycled();
        if (!this.D) {
            this.D = true;
            return;
        }
        if (this.b.isEmpty()) {
            th = null;
        } else {
            ArrayList arrayList = this.b;
            th = (Throwable) arrayList.get(arrayList.size() - 1);
        }
        v20.j("Already notified", th);
    }
}
