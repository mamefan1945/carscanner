package defpackage;

import com.bumptech.glide.load.engine.Engine;
import com.bumptech.glide.load.engine.executor.GlideExecutor;
import com.bumptech.glide.util.pool.FactoryPools;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class s50 {
    public final GlideExecutor a;
    public final GlideExecutor b;
    public final GlideExecutor c;
    public final GlideExecutor d;
    public final Engine e;
    public final Engine f;
    public final fc1 g = FactoryPools.threadSafe(150, new r50(this));

    public s50(GlideExecutor glideExecutor, GlideExecutor glideExecutor2, GlideExecutor glideExecutor3, GlideExecutor glideExecutor4, Engine engine, Engine engine2) {
        this.a = glideExecutor;
        this.b = glideExecutor2;
        this.c = glideExecutor3;
        this.d = glideExecutor4;
        this.e = engine;
        this.f = engine2;
    }
}
