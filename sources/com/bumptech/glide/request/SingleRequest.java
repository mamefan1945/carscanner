package com.bumptech.glide.request;

import android.content.Context;
import android.content.res.Resources;
import android.graphics.drawable.Drawable;
import android.util.Log;
import com.bumptech.glide.GlideBuilder;
import com.bumptech.glide.GlideContext;
import com.bumptech.glide.Priority;
import com.bumptech.glide.load.DataSource;
import com.bumptech.glide.load.Key;
import com.bumptech.glide.load.Transformation;
import com.bumptech.glide.load.engine.DiskCacheStrategy;
import com.bumptech.glide.load.engine.Engine;
import com.bumptech.glide.load.engine.GlideException;
import com.bumptech.glide.load.engine.Resource;
import com.bumptech.glide.load.resource.drawable.DrawableDecoderCompat;
import com.bumptech.glide.request.target.SizeReadyCallback;
import com.bumptech.glide.request.target.Target;
import com.bumptech.glide.request.transition.TransitionFactory;
import com.bumptech.glide.util.LogTime;
import com.bumptech.glide.util.Util;
import com.bumptech.glide.util.pool.GlideTrace;
import com.bumptech.glide.util.pool.StateVerifier;
import defpackage.b2;
import defpackage.tv1;
import java.util.Iterator;
import java.util.List;
import java.util.Map;
import java.util.concurrent.Executor;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class SingleRequest<R> implements Request, SizeReadyCallback, ResourceCallback {
    public static final boolean E = Log.isLoggable("GlideRequest", 2);
    public int A;
    public int B;
    public boolean C;
    public final RuntimeException D;
    public int a;
    public final String b;
    public final StateVerifier c;
    public final Object d;
    public final RequestListener e;
    public final RequestCoordinator f;
    public final Context g;
    public final GlideContext h;
    public final Object i;
    public final Class j;
    public final BaseRequestOptions k;
    public final int l;
    public final int m;
    public final Priority n;
    public final Target o;
    public final List p;
    public final TransitionFactory q;
    public final Executor r;
    public Resource s;
    public Engine.LoadStatus t;
    public long u;
    public volatile Engine v;
    public tv1 w;
    public Drawable x;
    public Drawable y;
    public Drawable z;

    public SingleRequest(Context context, GlideContext glideContext, Object obj, Object obj2, Class cls, BaseRequestOptions baseRequestOptions, int i, int i2, Priority priority, Target target, RequestListener requestListener, List list, RequestCoordinator requestCoordinator, Engine engine, TransitionFactory transitionFactory, Executor executor) {
        this.b = E ? String.valueOf(hashCode()) : null;
        this.c = StateVerifier.newInstance();
        this.d = obj;
        this.g = context;
        this.h = glideContext;
        this.i = obj2;
        this.j = cls;
        this.k = baseRequestOptions;
        this.l = i;
        this.m = i2;
        this.n = priority;
        this.o = target;
        this.e = requestListener;
        this.p = list;
        this.f = requestCoordinator;
        this.v = engine;
        this.q = transitionFactory;
        this.r = executor;
        this.w = tv1.PENDING;
        if (this.D == null && glideContext.getExperiments().isEnabled(GlideBuilder.LogRequestOrigins.class)) {
            this.D = new RuntimeException("Glide request origin trace");
        }
    }

    public static <R> SingleRequest<R> obtain(Context context, GlideContext glideContext, Object obj, Object obj2, Class<R> cls, BaseRequestOptions<?> baseRequestOptions, int i, int i2, Priority priority, Target<R> target, RequestListener<R> requestListener, List<RequestListener<R>> list, RequestCoordinator requestCoordinator, Engine engine, TransitionFactory<? super R> transitionFactory, Executor executor) {
        return new SingleRequest<>(context, glideContext, obj, obj2, cls, baseRequestOptions, i, i2, priority, target, requestListener, list, requestCoordinator, engine, transitionFactory, executor);
    }

    /* JADX WARN: Code duplicated, block: B:44:0x00b6  */
    private void onLoadFailed(GlideException glideException, int i) {
        boolean zOnLoadFailed;
        this.c.throwIfRecycled();
        synchronized (this.d) {
            try {
                glideException.setOrigin(this.D);
                int logLevel = this.h.getLogLevel();
                if (logLevel <= i) {
                    Log.w("Glide", "Load failed for [" + this.i + "] with dimensions [" + this.A + "x" + this.B + "]", glideException);
                    if (logLevel <= 4) {
                        glideException.logRootCauses("Glide");
                    }
                }
                this.t = null;
                this.w = tv1.FAILED;
                RequestCoordinator requestCoordinator = this.f;
                if (requestCoordinator != null) {
                    requestCoordinator.onRequestFailed(this);
                }
                boolean z = true;
                this.C = true;
                try {
                    List<RequestListener> list = this.p;
                    if (list != null) {
                        zOnLoadFailed = false;
                        for (RequestListener requestListener : list) {
                            Object obj = this.i;
                            Target target = this.o;
                            RequestCoordinator requestCoordinator2 = this.f;
                            zOnLoadFailed |= requestListener.onLoadFailed(glideException, obj, target, requestCoordinator2 == null || !requestCoordinator2.getRoot().isAnyResourceSet());
                        }
                    } else {
                        zOnLoadFailed = false;
                    }
                    RequestListener requestListener2 = this.e;
                    if (requestListener2 != null) {
                        Object obj2 = this.i;
                        Target target2 = this.o;
                        RequestCoordinator requestCoordinator3 = this.f;
                        if (!requestListener2.onLoadFailed(glideException, obj2, target2, requestCoordinator3 == null || !requestCoordinator3.getRoot().isAnyResourceSet())) {
                            z = false;
                        }
                    } else {
                        z = false;
                    }
                    if (!(zOnLoadFailed | z)) {
                        e();
                    }
                    this.C = false;
                    GlideTrace.endSectionAsync("GlideRequest", this.a);
                } catch (Throwable th) {
                    this.C = false;
                    throw th;
                }
            } catch (Throwable th2) {
                throw th2;
            }
        }
    }

    private void onResourceReady(Resource<R> resource, R r, DataSource dataSource, boolean z) {
        boolean zOnResourceReady;
        boolean z2 = true;
        RequestCoordinator requestCoordinator = this.f;
        boolean z3 = requestCoordinator == null || !requestCoordinator.getRoot().isAnyResourceSet();
        this.w = tv1.COMPLETE;
        this.s = resource;
        if (this.h.getLogLevel() <= 3) {
            Log.d("Glide", "Finished loading " + r.getClass().getSimpleName() + " from " + dataSource + " for " + this.i + " with size [" + this.A + "x" + this.B + "] in " + LogTime.getElapsedMillis(this.u) + " ms");
        }
        if (requestCoordinator != null) {
            requestCoordinator.onRequestSuccess(this);
        }
        this.C = true;
        try {
            List list = this.p;
            if (list != null) {
                Iterator it = list.iterator();
                zOnResourceReady = false;
                while (it.hasNext()) {
                    R r2 = r;
                    DataSource dataSource2 = dataSource;
                    zOnResourceReady |= ((RequestListener) it.next()).onResourceReady(r2, this.i, this.o, dataSource2, z3);
                    r = r2;
                    dataSource = dataSource2;
                }
            } else {
                zOnResourceReady = false;
            }
            R r3 = r;
            DataSource dataSource3 = dataSource;
            RequestListener requestListener = this.e;
            if (requestListener == null || !requestListener.onResourceReady(r3, this.i, this.o, dataSource3, z3)) {
                z2 = false;
            }
            if (!(zOnResourceReady | z2)) {
                this.o.onResourceReady(r3, this.q.build(dataSource3, z3));
            }
            this.C = false;
            GlideTrace.endSectionAsync("GlideRequest", this.a);
        } catch (Throwable th) {
            this.C = false;
            throw th;
        }
    }

    public final Drawable a() {
        if (this.z == null) {
            BaseRequestOptions baseRequestOptions = this.k;
            Drawable fallbackDrawable = baseRequestOptions.getFallbackDrawable();
            this.z = fallbackDrawable;
            if (fallbackDrawable == null && baseRequestOptions.getFallbackId() > 0) {
                this.z = c(baseRequestOptions.getFallbackId());
            }
        }
        return this.z;
    }

    public final Drawable b() {
        if (this.y == null) {
            BaseRequestOptions baseRequestOptions = this.k;
            Drawable placeholderDrawable = baseRequestOptions.getPlaceholderDrawable();
            this.y = placeholderDrawable;
            if (placeholderDrawable == null && baseRequestOptions.getPlaceholderId() > 0) {
                this.y = c(baseRequestOptions.getPlaceholderId());
            }
        }
        return this.y;
    }

    @Override // com.bumptech.glide.request.Request
    public void begin() {
        synchronized (this.d) {
            try {
                if (this.C) {
                    throw new IllegalStateException("You can't start or clear loads in RequestListener or Target callbacks. If you're trying to start a fallback request when a load fails, use RequestBuilder#error(RequestBuilder). Otherwise consider posting your into() or clear() calls to the main thread using a Handler instead.");
                }
                this.c.throwIfRecycled();
                this.u = LogTime.getLogTime();
                if (this.i == null) {
                    if (Util.isValidDimensions(this.l, this.m)) {
                        this.A = this.l;
                        this.B = this.m;
                    }
                    onLoadFailed(new GlideException("Received null model"), a() == null ? 5 : 3);
                    return;
                }
                tv1 tv1Var = this.w;
                if (tv1Var == tv1.RUNNING) {
                    throw new IllegalArgumentException("Cannot restart a running request");
                }
                if (tv1Var == tv1.COMPLETE) {
                    onResourceReady(this.s, DataSource.MEMORY_CACHE, false);
                    return;
                }
                List<RequestListener> list = this.p;
                if (list != null) {
                    for (RequestListener requestListener : list) {
                    }
                }
                this.a = GlideTrace.beginSectionAsync("GlideRequest");
                tv1 tv1Var2 = tv1.WAITING_FOR_SIZE;
                this.w = tv1Var2;
                if (Util.isValidDimensions(this.l, this.m)) {
                    onSizeReady(this.l, this.m);
                } else {
                    this.o.getSize(this);
                }
                tv1 tv1Var3 = this.w;
                if (tv1Var3 == tv1.RUNNING || tv1Var3 == tv1Var2) {
                    RequestCoordinator requestCoordinator = this.f;
                    if (requestCoordinator == null || requestCoordinator.canNotifyStatusChanged(this)) {
                        this.o.onLoadStarted(b());
                    }
                }
                if (E) {
                    d("finished run method in " + LogTime.getElapsedMillis(this.u));
                }
            } catch (Throwable th) {
                throw th;
            }
        }
    }

    public final Drawable c(int i) {
        BaseRequestOptions baseRequestOptions = this.k;
        Resources.Theme theme = baseRequestOptions.getTheme();
        Context context = this.g;
        return DrawableDecoderCompat.getDrawable(context, i, theme != null ? baseRequestOptions.getTheme() : context.getTheme());
    }

    @Override // com.bumptech.glide.request.Request
    public void clear() {
        synchronized (this.d) {
            try {
                if (this.C) {
                    throw new IllegalStateException("You can't start or clear loads in RequestListener or Target callbacks. If you're trying to start a fallback request when a load fails, use RequestBuilder#error(RequestBuilder). Otherwise consider posting your into() or clear() calls to the main thread using a Handler instead.");
                }
                this.c.throwIfRecycled();
                tv1 tv1Var = this.w;
                tv1 tv1Var2 = tv1.CLEARED;
                if (tv1Var == tv1Var2) {
                    return;
                }
                if (this.C) {
                    throw new IllegalStateException("You can't start or clear loads in RequestListener or Target callbacks. If you're trying to start a fallback request when a load fails, use RequestBuilder#error(RequestBuilder). Otherwise consider posting your into() or clear() calls to the main thread using a Handler instead.");
                }
                this.c.throwIfRecycled();
                this.o.removeCallback(this);
                Engine.LoadStatus loadStatus = this.t;
                Resource<?> resource = null;
                if (loadStatus != null) {
                    loadStatus.cancel();
                    this.t = null;
                }
                Resource<?> resource2 = this.s;
                if (resource2 != null) {
                    this.s = null;
                    resource = resource2;
                }
                RequestCoordinator requestCoordinator = this.f;
                if (requestCoordinator == null || requestCoordinator.canNotifyCleared(this)) {
                    this.o.onLoadCleared(b());
                }
                GlideTrace.endSectionAsync("GlideRequest", this.a);
                this.w = tv1Var2;
                if (resource != null) {
                    this.v.release(resource);
                }
            } catch (Throwable th) {
                throw th;
            }
        }
    }

    public final void d(String str) {
        StringBuilder sbU = b2.u(str, " this: ");
        sbU.append(this.b);
        Log.v("GlideRequest", sbU.toString());
    }

    public final void e() {
        RequestCoordinator requestCoordinator = this.f;
        if (requestCoordinator == null || requestCoordinator.canNotifyStatusChanged(this)) {
            Drawable drawableA = this.i == null ? a() : null;
            if (drawableA == null) {
                if (this.x == null) {
                    BaseRequestOptions baseRequestOptions = this.k;
                    Drawable errorPlaceholder = baseRequestOptions.getErrorPlaceholder();
                    this.x = errorPlaceholder;
                    if (errorPlaceholder == null && baseRequestOptions.getErrorId() > 0) {
                        this.x = c(baseRequestOptions.getErrorId());
                    }
                }
                drawableA = this.x;
            }
            if (drawableA == null) {
                drawableA = b();
            }
            this.o.onLoadFailed(drawableA);
        }
    }

    @Override // com.bumptech.glide.request.ResourceCallback
    public Object getLock() {
        this.c.throwIfRecycled();
        return this.d;
    }

    @Override // com.bumptech.glide.request.Request
    public boolean isAnyResourceSet() {
        boolean z;
        synchronized (this.d) {
            z = this.w == tv1.COMPLETE;
        }
        return z;
    }

    @Override // com.bumptech.glide.request.Request
    public boolean isCleared() {
        boolean z;
        synchronized (this.d) {
            z = this.w == tv1.CLEARED;
        }
        return z;
    }

    @Override // com.bumptech.glide.request.Request
    public boolean isComplete() {
        boolean z;
        synchronized (this.d) {
            z = this.w == tv1.COMPLETE;
        }
        return z;
    }

    @Override // com.bumptech.glide.request.Request
    public boolean isEquivalentTo(Request request) {
        int i;
        int i2;
        Object obj;
        Class cls;
        BaseRequestOptions baseRequestOptions;
        Priority priority;
        int size;
        int i3;
        int i4;
        Object obj2;
        Class cls2;
        BaseRequestOptions baseRequestOptions2;
        Priority priority2;
        int size2;
        if (!(request instanceof SingleRequest)) {
            return false;
        }
        synchronized (this.d) {
            try {
                i = this.l;
                i2 = this.m;
                obj = this.i;
                cls = this.j;
                baseRequestOptions = this.k;
                priority = this.n;
                List list = this.p;
                size = list != null ? list.size() : 0;
            } catch (Throwable th) {
                throw th;
            }
        }
        SingleRequest singleRequest = (SingleRequest) request;
        synchronized (singleRequest.d) {
            try {
                i3 = singleRequest.l;
                i4 = singleRequest.m;
                obj2 = singleRequest.i;
                cls2 = singleRequest.j;
                baseRequestOptions2 = singleRequest.k;
                priority2 = singleRequest.n;
                List list2 = singleRequest.p;
                size2 = list2 != null ? list2.size() : 0;
            } catch (Throwable th2) {
                throw th2;
            }
        }
        return i == i3 && i2 == i4 && Util.bothModelsNullEquivalentOrEquals(obj, obj2) && cls.equals(cls2) && Util.bothBaseRequestOptionsNullEquivalentOrEquals(baseRequestOptions, baseRequestOptions2) && priority == priority2 && size == size2;
    }

    @Override // com.bumptech.glide.request.Request
    public boolean isRunning() {
        boolean z;
        synchronized (this.d) {
            try {
                tv1 tv1Var = this.w;
                z = tv1Var == tv1.RUNNING || tv1Var == tv1.WAITING_FOR_SIZE;
            } catch (Throwable th) {
                throw th;
            }
        }
        return z;
    }

    @Override // com.bumptech.glide.request.target.SizeReadyCallback
    public void onSizeReady(int i, int i2) throws Throwable {
        Object obj;
        int iRound = i;
        this.c.throwIfRecycled();
        Object obj2 = this.d;
        synchronized (obj2) {
            try {
                try {
                    boolean z = E;
                    if (z) {
                        d("Got onSizeReady in " + LogTime.getElapsedMillis(this.u));
                    }
                    if (this.w != tv1.WAITING_FOR_SIZE) {
                        return;
                    }
                    tv1 tv1Var = tv1.RUNNING;
                    this.w = tv1Var;
                    float sizeMultiplier = this.k.getSizeMultiplier();
                    if (iRound != Integer.MIN_VALUE) {
                        iRound = Math.round(iRound * sizeMultiplier);
                    }
                    this.A = iRound;
                    this.B = i2 == Integer.MIN_VALUE ? i2 : Math.round(sizeMultiplier * i2);
                    if (z) {
                        d("finished setup for calling load in " + LogTime.getElapsedMillis(this.u));
                    }
                    Engine engine = this.v;
                    GlideContext glideContext = this.h;
                    Object obj3 = this.i;
                    Key signature = this.k.getSignature();
                    try {
                        int i3 = this.A;
                        int i4 = this.B;
                        Class<?> resourceClass = this.k.getResourceClass();
                        Class<R> cls = this.j;
                        try {
                            Priority priority = this.n;
                            DiskCacheStrategy diskCacheStrategy = this.k.getDiskCacheStrategy();
                            Map<Class<?>, Transformation<?>> transformations = this.k.getTransformations();
                            boolean zIsTransformationRequired = this.k.isTransformationRequired();
                            BaseRequestOptions baseRequestOptions = this.k;
                            try {
                                this.t = engine.load(glideContext, obj3, signature, i3, i4, resourceClass, cls, priority, diskCacheStrategy, transformations, zIsTransformationRequired, baseRequestOptions.y, baseRequestOptions.getOptions(), this.k.isMemoryCacheable(), this.k.getUseUnlimitedSourceGeneratorsPool(), this.k.getUseAnimationPool(), this.k.getOnlyRetrieveFromCache(), this, this.r);
                                if (this.w != tv1Var) {
                                    this.t = null;
                                }
                                if (z) {
                                    d("finished onSizeReady in " + LogTime.getElapsedMillis(this.u));
                                }
                            } catch (Throwable th) {
                                th = th;
                                obj = obj2;
                                throw th;
                            }
                        } catch (Throwable th2) {
                            th = th2;
                            obj = obj2;
                        }
                    } catch (Throwable th3) {
                        th = th3;
                        obj = obj2;
                    }
                } catch (Throwable th4) {
                    th = th4;
                    obj = obj2;
                }
            } catch (Throwable th5) {
                th = th5;
            }
        }
    }

    @Override // com.bumptech.glide.request.Request
    public void pause() {
        synchronized (this.d) {
            try {
                if (isRunning()) {
                    clear();
                }
            } catch (Throwable th) {
                throw th;
            }
        }
    }

    public final String toString() {
        Object obj;
        Class cls;
        synchronized (this.d) {
            obj = this.i;
            cls = this.j;
        }
        return super.toString() + "[model=" + obj + ", transcodeClass=" + cls + "]";
    }

    @Override // com.bumptech.glide.request.ResourceCallback
    public void onLoadFailed(GlideException glideException) {
        onLoadFailed(glideException, 5);
    }

    /* JADX WARN: Multi-variable type inference failed */
    @Override // com.bumptech.glide.request.ResourceCallback
    public void onResourceReady(Resource<?> resource, DataSource dataSource, boolean z) {
        String str;
        this.c.throwIfRecycled();
        Resource<?> resource2 = null;
        try {
            synchronized (this.d) {
                try {
                    this.t = null;
                    if (resource == null) {
                        onLoadFailed(new GlideException("Expected to receive a Resource<R> with an object of " + this.j + " inside, but instead got null."));
                        return;
                    }
                    Object obj = resource.get();
                    try {
                        if (obj != null && this.j.isAssignableFrom(obj.getClass())) {
                            RequestCoordinator requestCoordinator = this.f;
                            if (!(requestCoordinator == null || requestCoordinator.canSetImage(this))) {
                                this.s = null;
                                this.w = tv1.COMPLETE;
                                GlideTrace.endSectionAsync("GlideRequest", this.a);
                            } else {
                                onResourceReady(resource, obj, dataSource, z);
                                return;
                            }
                        } else {
                            this.s = null;
                            StringBuilder sb = new StringBuilder("Expected to receive an object of ");
                            sb.append(this.j);
                            sb.append(" but instead got ");
                            sb.append(obj != null ? obj.getClass() : "");
                            sb.append("{");
                            sb.append(obj);
                            sb.append("} inside Resource{");
                            sb.append(resource);
                            sb.append("}.");
                            if (obj != null) {
                                str = "";
                            } else {
                                str = " To indicate failure return a null Resource object, rather than a Resource object containing null data.";
                            }
                            sb.append(str);
                            onLoadFailed(new GlideException(sb.toString()));
                        }
                        this.v.release(resource);
                    } catch (Throwable th) {
                        resource2 = resource;
                        th = th;
                        throw th;
                    }
                } catch (Throwable th2) {
                    th = th2;
                }
            }
        } catch (Throwable th3) {
            if (resource2 != null) {
                this.v.release(resource2);
            }
            throw th3;
        }
    }
}
