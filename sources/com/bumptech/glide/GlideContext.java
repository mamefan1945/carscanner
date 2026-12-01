package com.bumptech.glide;

import android.content.Context;
import android.content.ContextWrapper;
import android.widget.ImageView;
import com.bumptech.glide.load.engine.Engine;
import com.bumptech.glide.load.engine.bitmap_recycle.ArrayPool;
import com.bumptech.glide.request.RequestListener;
import com.bumptech.glide.request.RequestOptions;
import com.bumptech.glide.request.target.ImageViewTargetFactory;
import com.bumptech.glide.request.target.ViewTarget;
import com.bumptech.glide.util.GlideSuppliers;
import java.util.List;
import java.util.Map;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public class GlideContext extends ContextWrapper {
    public static final GenericTransitionOptions k = new GenericTransitionOptions();
    public final ArrayPool a;
    public final GlideSuppliers.GlideSupplier b;
    public final ImageViewTargetFactory c;
    public final Glide.RequestOptionsFactory d;
    public final List e;
    public final Map f;
    public final Engine g;
    public final GlideExperiments h;
    public final int i;
    public RequestOptions j;

    public GlideContext(Context context, ArrayPool arrayPool, GlideSuppliers.GlideSupplier<Registry> glideSupplier, ImageViewTargetFactory imageViewTargetFactory, Glide.RequestOptionsFactory requestOptionsFactory, Map<Class<?>, TransitionOptions<?, ?>> map, List<RequestListener<Object>> list, Engine engine, GlideExperiments glideExperiments, int i) {
        super(context.getApplicationContext());
        this.a = arrayPool;
        this.c = imageViewTargetFactory;
        this.d = requestOptionsFactory;
        this.e = list;
        this.f = map;
        this.g = engine;
        this.h = glideExperiments;
        this.i = i;
        this.b = GlideSuppliers.memorize(glideSupplier);
    }

    public <X> ViewTarget<ImageView, X> buildImageViewTarget(ImageView imageView, Class<X> cls) {
        return this.c.buildTarget(imageView, cls);
    }

    public ArrayPool getArrayPool() {
        return this.a;
    }

    public List<RequestListener<Object>> getDefaultRequestListeners() {
        return this.e;
    }

    public synchronized RequestOptions getDefaultRequestOptions() {
        RequestOptions requestOptionsLock;
        requestOptionsLock = this.j;
        if (requestOptionsLock == null) {
            requestOptionsLock = this.d.build().lock();
            this.j = requestOptionsLock;
        }
        return requestOptionsLock;
    }

    public <T> TransitionOptions<?, T> getDefaultTransitionOptions(Class<T> cls) {
        Map map = this.f;
        TransitionOptions<?, T> transitionOptions = (TransitionOptions) map.get(cls);
        if (transitionOptions == null) {
            for (Map.Entry entry : map.entrySet()) {
                if (((Class) entry.getKey()).isAssignableFrom(cls)) {
                    transitionOptions = (TransitionOptions) entry.getValue();
                }
            }
        }
        return transitionOptions == null ? k : transitionOptions;
    }

    public Engine getEngine() {
        return this.g;
    }

    public GlideExperiments getExperiments() {
        return this.h;
    }

    public int getLogLevel() {
        return this.i;
    }

    public Registry getRegistry() {
        return (Registry) this.b.get();
    }
}
