package com.bumptech.glide;

import android.content.ComponentCallbacks2;
import android.content.Context;
import android.content.res.Configuration;
import android.graphics.Bitmap;
import android.graphics.drawable.Drawable;
import android.net.Uri;
import android.view.View;
import com.bumptech.glide.load.engine.DiskCacheStrategy;
import com.bumptech.glide.load.resource.gif.GifDrawable;
import com.bumptech.glide.manager.ConnectivityMonitor;
import com.bumptech.glide.manager.ConnectivityMonitorFactory;
import com.bumptech.glide.manager.Lifecycle;
import com.bumptech.glide.manager.LifecycleListener;
import com.bumptech.glide.manager.RequestManagerTreeNode;
import com.bumptech.glide.manager.RequestTracker;
import com.bumptech.glide.manager.TargetTracker;
import com.bumptech.glide.request.Request;
import com.bumptech.glide.request.RequestListener;
import com.bumptech.glide.request.RequestOptions;
import com.bumptech.glide.request.target.Target;
import com.bumptech.glide.util.Util;
import defpackage.h2;
import defpackage.wk1;
import defpackage.xk1;
import java.io.File;
import java.net.URL;
import java.util.ArrayList;
import java.util.Iterator;
import java.util.concurrent.CopyOnWriteArrayList;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public class RequestManager implements ComponentCallbacks2, LifecycleListener {
    public static final RequestOptions k = RequestOptions.decodeTypeOf(Bitmap.class).lock();
    public static final RequestOptions l = RequestOptions.decodeTypeOf(GifDrawable.class).lock();
    public static final RequestOptions m = RequestOptions.diskCacheStrategyOf(DiskCacheStrategy.DATA).priority(Priority.LOW).skipMemoryCache(true);
    public final Lifecycle a;
    public final RequestTracker b;
    public final RequestManagerTreeNode c;
    protected final Context context;
    public final TargetTracker d;
    public final h2 e;
    public final ConnectivityMonitor f;
    public final CopyOnWriteArrayList g;
    protected final Glide glide;
    public RequestOptions h;
    public boolean i;
    public boolean j;

    public RequestManager(Glide glide, Lifecycle lifecycle, RequestManagerTreeNode requestManagerTreeNode, RequestTracker requestTracker, ConnectivityMonitorFactory connectivityMonitorFactory, Context context) {
        this.d = new TargetTracker();
        h2 h2Var = new h2(this, (byte) 14);
        this.e = h2Var;
        this.glide = glide;
        this.a = lifecycle;
        this.c = requestManagerTreeNode;
        this.b = requestTracker;
        this.context = context;
        ConnectivityMonitor connectivityMonitorBuild = connectivityMonitorFactory.build(context.getApplicationContext(), new xk1(this, requestTracker));
        this.f = connectivityMonitorBuild;
        synchronized (glide.h) {
            if (glide.h.contains(this)) {
                throw new IllegalStateException("Cannot register already registered manager");
            }
            glide.h.add(this);
        }
        if (Util.isOnBackgroundThread()) {
            Util.postOnUiThread(h2Var);
        } else {
            lifecycle.d(this);
        }
        lifecycle.d(connectivityMonitorBuild);
        this.g = new CopyOnWriteArrayList(glide.d.getDefaultRequestListeners());
        setRequestOptions(glide.d.getDefaultRequestOptions());
    }

    public final synchronized void a() {
        try {
            Iterator<Target<?>> it = this.d.getAll().iterator();
            while (it.hasNext()) {
                clear(it.next());
            }
            this.d.clear();
        } catch (Throwable th) {
            throw th;
        }
    }

    public RequestManager addDefaultRequestListener(RequestListener<Object> requestListener) {
        this.g.add(requestListener);
        return this;
    }

    public synchronized RequestManager applyDefaultRequestOptions(RequestOptions requestOptions) {
        c(requestOptions);
        return this;
    }

    public <ResourceType> RequestBuilder<ResourceType> as(Class<ResourceType> cls) {
        return new RequestBuilder<>(this.glide, this, cls, this.context);
    }

    public RequestBuilder<Bitmap> asBitmap() {
        return as(Bitmap.class).apply(k);
    }

    public RequestBuilder<Drawable> asDrawable() {
        return as(Drawable.class);
    }

    public RequestBuilder<File> asFile() {
        return as(File.class).apply(RequestOptions.skipMemoryCacheOf(true));
    }

    public RequestBuilder<GifDrawable> asGif() {
        return as(GifDrawable.class).apply(l);
    }

    public final synchronized boolean b(Target target) {
        Request request = target.getRequest();
        if (request == null) {
            return true;
        }
        if (!this.b.clearAndRemove(request)) {
            return false;
        }
        this.d.untrack(target);
        target.setRequest(null);
        return true;
    }

    public final synchronized void c(RequestOptions requestOptions) {
        this.h = this.h.apply(requestOptions);
    }

    public void clear(Target<?> target) {
        if (target == null) {
            return;
        }
        boolean zB = b(target);
        Request request = target.getRequest();
        if (zB) {
            return;
        }
        Glide glide = this.glide;
        synchronized (glide.h) {
            try {
                ArrayList arrayList = glide.h;
                int size = arrayList.size();
                int i = 0;
                while (i < size) {
                    Object obj = arrayList.get(i);
                    i++;
                    if (((RequestManager) obj).b(target)) {
                        return;
                    }
                }
                if (request != null) {
                    target.setRequest(null);
                    request.clear();
                }
            } catch (Throwable th) {
                throw th;
            }
        }
    }

    public synchronized RequestManager clearOnStop() {
        this.j = true;
        return this;
    }

    public RequestBuilder<File> download(Object obj) {
        return downloadOnly().mo20load(obj);
    }

    public RequestBuilder<File> downloadOnly() {
        return as(File.class).apply(m);
    }

    public synchronized boolean isPaused() {
        return this.b.isPaused();
    }

    @Override // 
    /* JADX INFO: renamed from: load, reason: merged with bridge method [inline-methods] */
    public RequestBuilder<Drawable> mo24load(Bitmap bitmap) {
        return asDrawable().mo15load(bitmap);
    }

    @Override // com.bumptech.glide.manager.LifecycleListener
    public synchronized void onDestroy() {
        this.d.onDestroy();
        a();
        this.b.clearRequests();
        this.a.e(this);
        this.a.e(this.f);
        Util.removeCallbacksOnUiThread(this.e);
        this.glide.c(this);
    }

    @Override // com.bumptech.glide.manager.LifecycleListener
    public synchronized void onStart() {
        resumeRequests();
        this.d.onStart();
    }

    @Override // com.bumptech.glide.manager.LifecycleListener
    public synchronized void onStop() {
        try {
            this.d.onStop();
            if (this.j) {
                a();
            } else {
                pauseRequests();
            }
        } catch (Throwable th) {
            throw th;
        }
    }

    @Override // android.content.ComponentCallbacks2
    public void onTrimMemory(int i) {
        if (i == 60 && this.i) {
            pauseAllRequestsRecursive();
        }
    }

    public synchronized void pauseAllRequests() {
        this.b.pauseAllRequests();
    }

    public synchronized void pauseAllRequestsRecursive() {
        pauseAllRequests();
        Iterator it = this.c.n().iterator();
        while (it.hasNext()) {
            ((RequestManager) it.next()).pauseAllRequests();
        }
    }

    public synchronized void pauseRequests() {
        this.b.pauseRequests();
    }

    public synchronized void pauseRequestsRecursive() {
        pauseRequests();
        Iterator it = this.c.n().iterator();
        while (it.hasNext()) {
            ((RequestManager) it.next()).pauseRequests();
        }
    }

    public synchronized void resumeRequests() {
        this.b.resumeRequests();
    }

    public synchronized void resumeRequestsRecursive() {
        Util.assertMainThread();
        resumeRequests();
        Iterator it = this.c.n().iterator();
        while (it.hasNext()) {
            ((RequestManager) it.next()).resumeRequests();
        }
    }

    public synchronized RequestManager setDefaultRequestOptions(RequestOptions requestOptions) {
        setRequestOptions(requestOptions);
        return this;
    }

    public void setPauseAllRequestsOnTrimMemoryModerate(boolean z) {
        this.i = z;
    }

    public synchronized void setRequestOptions(RequestOptions requestOptions) {
        this.h = requestOptions.mo14clone().autoClone();
    }

    public final synchronized String toString() {
        return super.toString() + "{tracker=" + this.b + ", treeNode=" + this.c + "}";
    }

    @Override // android.content.ComponentCallbacks
    public void onLowMemory() {
    }

    @Override // 
    /* JADX INFO: renamed from: load, reason: merged with bridge method [inline-methods] */
    public RequestBuilder<Drawable> mo25load(Drawable drawable) {
        return asDrawable().mo16load(drawable);
    }

    @Override // 
    /* JADX INFO: renamed from: load, reason: merged with bridge method [inline-methods] */
    public RequestBuilder<Drawable> mo30load(String str) {
        return asDrawable().mo21load(str);
    }

    @Override // 
    /* JADX INFO: renamed from: load, reason: merged with bridge method [inline-methods] */
    public RequestBuilder<Drawable> mo26load(Uri uri) {
        return asDrawable().mo17load(uri);
    }

    @Override // 
    /* JADX INFO: renamed from: load, reason: merged with bridge method [inline-methods] */
    public RequestBuilder<Drawable> mo27load(File file) {
        return asDrawable().mo18load(file);
    }

    @Override // 
    /* JADX INFO: renamed from: load, reason: merged with bridge method [inline-methods] */
    public RequestBuilder<Drawable> mo28load(Integer num) {
        return asDrawable().mo19load(num);
    }

    @Override // android.content.ComponentCallbacks
    public void onConfigurationChanged(Configuration configuration) {
    }

    @Override // 
    @Deprecated
    /* JADX INFO: renamed from: load, reason: merged with bridge method [inline-methods] */
    public RequestBuilder<Drawable> mo31load(URL url) {
        return asDrawable().mo22load(url);
    }

    @Override // 
    /* JADX INFO: renamed from: load, reason: merged with bridge method [inline-methods] */
    public RequestBuilder<Drawable> mo32load(byte[] bArr) {
        return asDrawable().mo23load(bArr);
    }

    @Override // 
    /* JADX INFO: renamed from: load, reason: merged with bridge method [inline-methods] */
    public RequestBuilder<Drawable> mo29load(Object obj) {
        return asDrawable().mo20load(obj);
    }

    public void clear(View view) {
        clear(new wk1(view, (byte) 0));
    }

    public RequestManager(Glide glide, Lifecycle lifecycle, RequestManagerTreeNode requestManagerTreeNode, Context context) {
        this(glide, lifecycle, requestManagerTreeNode, new RequestTracker(), glide.g, context);
    }
}
