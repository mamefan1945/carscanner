package defpackage;

import com.bumptech.glide.load.Key;
import com.bumptech.glide.load.engine.Engine;
import com.bumptech.glide.load.engine.Resource;
import java.lang.ref.ReferenceQueue;
import java.util.HashMap;
import java.util.concurrent.ExecutorService;
import java.util.concurrent.Executors;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class j2 {
    public final boolean a;
    public final ExecutorService b;
    public final HashMap c;
    public final ReferenceQueue d;
    public Engine e;
    public volatile boolean f;

    public j2(boolean z) {
        ExecutorService executorServiceNewSingleThreadExecutor = Executors.newSingleThreadExecutor(new g2((byte) 0));
        this.c = new HashMap();
        this.d = new ReferenceQueue();
        this.a = z;
        this.b = executorServiceNewSingleThreadExecutor;
        executorServiceNewSingleThreadExecutor.execute(new h2(this, (byte) 0));
    }

    public final synchronized void a(Key key, d60 d60Var) {
        i2 i2Var = (i2) this.c.put(key, new i2(key, d60Var, this.d, this.a));
        if (i2Var != null) {
            i2Var.c = null;
            i2Var.clear();
        }
    }

    public final void b(i2 i2Var) {
        Resource resource;
        synchronized (this) {
            this.c.remove(i2Var.a);
            if (i2Var.b && (resource = i2Var.c) != null) {
                this.e.d(i2Var.a, new d60(resource, true, false, i2Var.a, this.e));
            }
        }
    }
}
