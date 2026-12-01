package com.bumptech.glide;

import android.content.Context;
import android.graphics.Bitmap;
import android.graphics.drawable.Drawable;
import android.net.Uri;
import android.widget.ImageView;
import com.bumptech.glide.load.engine.DiskCacheStrategy;
import com.bumptech.glide.request.BaseRequestOptions;
import com.bumptech.glide.request.ErrorRequestCoordinator;
import com.bumptech.glide.request.FutureTarget;
import com.bumptech.glide.request.Request;
import com.bumptech.glide.request.RequestCoordinator;
import com.bumptech.glide.request.RequestFutureTarget;
import com.bumptech.glide.request.RequestListener;
import com.bumptech.glide.request.RequestOptions;
import com.bumptech.glide.request.SingleRequest;
import com.bumptech.glide.request.ThumbnailRequestCoordinator;
import com.bumptech.glide.request.target.PreloadTarget;
import com.bumptech.glide.request.target.Target;
import com.bumptech.glide.request.target.ViewTarget;
import com.bumptech.glide.signature.AndroidResourceSignature;
import com.bumptech.glide.util.Executors;
import com.bumptech.glide.util.Preconditions;
import com.bumptech.glide.util.Util;
import defpackage.cs;
import defpackage.jj1;
import defpackage.my1;
import defpackage.qf;
import defpackage.uk1;
import java.io.File;
import java.net.URL;
import java.util.ArrayList;
import java.util.Arrays;
import java.util.Iterator;
import java.util.List;
import java.util.Objects;
import java.util.concurrent.Executor;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public class RequestBuilder<TranscodeType> extends BaseRequestOptions<RequestBuilder<TranscodeType>> implements Cloneable {
    protected static final RequestOptions DOWNLOAD_ONLY_OPTIONS = new RequestOptions().diskCacheStrategy(DiskCacheStrategy.DATA).priority(Priority.LOW).skipMemoryCache(true);
    public final Context A;
    public final RequestManager B;
    public final Class C;
    public final Glide D;
    public final GlideContext E;
    public TransitionOptions F;
    public Object G;
    public ArrayList H;
    public RequestBuilder I;
    public RequestBuilder J;
    public Float K;
    public boolean L;
    public boolean M;
    public boolean N;

    public RequestBuilder(Glide glide, RequestManager requestManager, Class<TranscodeType> cls, Context context) {
        RequestOptions requestOptions;
        this.L = true;
        this.D = glide;
        this.B = requestManager;
        this.C = cls;
        this.A = context;
        this.F = requestManager.glide.d.getDefaultTransitionOptions(cls);
        this.E = glide.d;
        Iterator it = requestManager.g.iterator();
        while (it.hasNext()) {
            addListener((RequestListener) it.next());
        }
        synchronized (requestManager) {
            requestOptions = requestManager.h;
        }
        apply(requestOptions);
    }

    public RequestBuilder<TranscodeType> addListener(RequestListener<TranscodeType> requestListener) {
        if (isAutoCloneEnabled()) {
            return mo14clone().addListener(requestListener);
        }
        if (requestListener != null) {
            ArrayList arrayList = this.H;
            if (arrayList == null) {
                arrayList = new ArrayList();
                this.H = arrayList;
            }
            arrayList.add(requestListener);
        }
        return selfOrThrowIfLocked();
    }

    @Override // com.bumptech.glide.request.BaseRequestOptions
    /* JADX INFO: renamed from: d, reason: merged with bridge method [inline-methods] */
    public RequestBuilder apply(BaseRequestOptions baseRequestOptions) {
        Preconditions.checkNotNull(baseRequestOptions);
        return (RequestBuilder) super.apply(baseRequestOptions);
    }

    @Deprecated
    public <Y extends Target<File>> Y downloadOnly(Y y) {
        return (Y) getDownloadOnlyRequest().into(y);
    }

    /* JADX WARN: Code duplicated, block: B:33:0x00f8 A[RETURN] */
    /* JADX WARN: Code duplicated, block: B:34:0x00f9  */
    /* JADX WARN: Multi-variable type inference failed */
    /* JADX WARN: Type inference fix 'apply assigned field type' failed
    java.lang.UnsupportedOperationException: ArgType.getObject(), call class: class jadx.core.dex.instructions.args.ArgType$PrimitiveArg
    	at jadx.core.dex.instructions.args.ArgType.getObject(ArgType.java:596)
    	at jadx.core.dex.attributes.nodes.ClassTypeVarsAttr.getTypeVarsMapFor(ClassTypeVarsAttr.java:35)
    	at jadx.core.dex.nodes.utils.TypeUtils.replaceClassGenerics(TypeUtils.java:177)
    	at jadx.core.dex.visitors.typeinference.FixTypesVisitor.insertExplicitUseCast(FixTypesVisitor.java:397)
    	at jadx.core.dex.visitors.typeinference.FixTypesVisitor.tryFieldTypeWithNewCasts(FixTypesVisitor.java:359)
    	at jadx.core.dex.visitors.typeinference.FixTypesVisitor.applyFieldType(FixTypesVisitor.java:309)
    	at jadx.core.dex.visitors.typeinference.FixTypesVisitor.visit(FixTypesVisitor.java:94)
     */
    public final Request e(int i, int i2, Priority priority, TransitionOptions transitionOptions, BaseRequestOptions baseRequestOptions, RequestCoordinator requestCoordinator, RequestListener requestListener, Target target, Object obj, Executor executor) {
        RequestCoordinator requestCoordinator2;
        RequestCoordinator errorRequestCoordinator;
        RequestBuilder<TranscodeType> requestBuilder;
        Request requestI;
        ThumbnailRequestCoordinator thumbnailRequestCoordinator;
        int overrideWidth;
        int overrideHeight;
        if (this.J != null) {
            errorRequestCoordinator = new ErrorRequestCoordinator(obj, requestCoordinator);
            requestCoordinator2 = errorRequestCoordinator;
        } else {
            requestCoordinator2 = null;
            errorRequestCoordinator = requestCoordinator;
        }
        RequestBuilder requestBuilder2 = this.I;
        if (requestBuilder2 == null) {
            if (this.K != null) {
                thumbnailRequestCoordinator = new ThumbnailRequestCoordinator(obj, errorRequestCoordinator);
                thumbnailRequestCoordinator.setRequests(i(i, i2, priority, transitionOptions, baseRequestOptions, thumbnailRequestCoordinator, requestListener, target, obj, executor), i(i, i2, g(priority), transitionOptions, baseRequestOptions.mo14clone().sizeMultiplier(this.K.floatValue()), thumbnailRequestCoordinator, requestListener, target, obj, executor));
                requestBuilder = this;
            } else {
                requestBuilder = this;
                requestI = requestBuilder.i(i, i2, priority, transitionOptions, baseRequestOptions, errorRequestCoordinator, requestListener, target, obj, executor);
            }
            if (requestCoordinator2 == null) {
                return requestI;
            }
            overrideWidth = requestBuilder.J.getOverrideWidth();
            overrideHeight = requestBuilder.J.getOverrideHeight();
            if (Util.isValidDimensions(i, i2) && !requestBuilder.J.isValidOverride()) {
                overrideWidth = baseRequestOptions.getOverrideWidth();
                overrideHeight = baseRequestOptions.getOverrideHeight();
            }
            RequestBuilder requestBuilder3 = requestBuilder.J;
            ErrorRequestCoordinator errorRequestCoordinator2 = requestCoordinator2;
            errorRequestCoordinator2.setRequests(requestI, requestBuilder3.e(overrideWidth, overrideHeight, requestBuilder3.getPriority(), requestBuilder3.F, requestBuilder.J, errorRequestCoordinator2, requestListener, target, obj, executor));
            return errorRequestCoordinator2;
        }
        if (this.N) {
            my1.k("You cannot use a request as both the main request and a thumbnail, consider using clone() on the request(s) passed to thumbnail()");
            return null;
        }
        TransitionOptions transitionOptions2 = requestBuilder2.L ? transitionOptions : requestBuilder2.F;
        Priority priority2 = requestBuilder2.isPrioritySet() ? this.I.getPriority() : g(priority);
        int overrideWidth2 = this.I.getOverrideWidth();
        int overrideHeight2 = this.I.getOverrideHeight();
        if (Util.isValidDimensions(i, i2) && !this.I.isValidOverride()) {
            overrideWidth2 = baseRequestOptions.getOverrideWidth();
            overrideHeight2 = baseRequestOptions.getOverrideHeight();
        }
        thumbnailRequestCoordinator = new ThumbnailRequestCoordinator(obj, errorRequestCoordinator);
        SingleRequest singleRequestI = i(i, i2, priority, transitionOptions, baseRequestOptions, thumbnailRequestCoordinator, requestListener, target, obj, executor);
        this.N = true;
        RequestBuilder requestBuilder4 = this.I;
        Request requestE = requestBuilder4.e(overrideWidth2, overrideHeight2, priority2, transitionOptions2, requestBuilder4, thumbnailRequestCoordinator, requestListener, target, obj, executor);
        this.N = false;
        thumbnailRequestCoordinator.setRequests(singleRequestI, requestE);
        requestBuilder = this;
        requestI = thumbnailRequestCoordinator;
        if (requestCoordinator2 == null) {
            return requestI;
        }
        overrideWidth = requestBuilder.J.getOverrideWidth();
        overrideHeight = requestBuilder.J.getOverrideHeight();
        if (Util.isValidDimensions(i, i2)) {
            overrideWidth = baseRequestOptions.getOverrideWidth();
            overrideHeight = baseRequestOptions.getOverrideHeight();
        }
        RequestBuilder requestBuilder5 = requestBuilder.J;
        ErrorRequestCoordinator errorRequestCoordinator3 = requestCoordinator2;
        errorRequestCoordinator3.setRequests(requestI, requestBuilder5.e(overrideWidth, overrideHeight, requestBuilder5.getPriority(), requestBuilder5.F, requestBuilder.J, errorRequestCoordinator3, requestListener, target, obj, executor));
        return errorRequestCoordinator3;
    }

    @Override // com.bumptech.glide.request.BaseRequestOptions
    public final boolean equals(Object obj) {
        if (!(obj instanceof RequestBuilder)) {
            return false;
        }
        RequestBuilder requestBuilder = (RequestBuilder) obj;
        return super.equals(requestBuilder) && Objects.equals(this.C, requestBuilder.C) && this.F.equals(requestBuilder.F) && Objects.equals(this.G, requestBuilder.G) && Objects.equals(this.H, requestBuilder.H) && Objects.equals(this.I, requestBuilder.I) && Objects.equals(this.J, requestBuilder.J) && Objects.equals(this.K, requestBuilder.K) && this.L == requestBuilder.L && this.M == requestBuilder.M;
    }

    public RequestBuilder<TranscodeType> error(Object obj) {
        return obj == null ? error((RequestBuilder) null) : error((RequestBuilder) mo14clone().error((RequestBuilder) null).thumbnail((RequestBuilder) null).mo20load(obj));
    }

    @Override // com.bumptech.glide.request.BaseRequestOptions
    /* JADX INFO: renamed from: f, reason: merged with bridge method [inline-methods] */
    public RequestBuilder mo14clone() {
        RequestBuilder requestBuilder = (RequestBuilder) super.mo14clone();
        requestBuilder.F = requestBuilder.F.m33clone();
        if (requestBuilder.H != null) {
            requestBuilder.H = new ArrayList(requestBuilder.H);
        }
        RequestBuilder requestBuilder2 = requestBuilder.I;
        if (requestBuilder2 != null) {
            requestBuilder.I = requestBuilder2.mo14clone();
        }
        RequestBuilder requestBuilder3 = requestBuilder.J;
        if (requestBuilder3 != null) {
            requestBuilder.J = requestBuilder3.mo14clone();
        }
        return requestBuilder;
    }

    public final Priority g(Priority priority) {
        int i = uk1.b[priority.ordinal()];
        if (i == 1) {
            return Priority.NORMAL;
        }
        if (i == 2) {
            return Priority.HIGH;
        }
        if (i == 3 || i == 4) {
            return Priority.IMMEDIATE;
        }
        cs.a(getPriority(), "unknown priority: ");
        return null;
    }

    public RequestBuilder<File> getDownloadOnlyRequest() {
        return new RequestBuilder(File.class, this).apply(DOWNLOAD_ONLY_OPTIONS);
    }

    public final RequestBuilder h(Object obj) {
        if (isAutoCloneEnabled()) {
            return mo14clone().h(obj);
        }
        this.G = obj;
        this.M = true;
        return selfOrThrowIfLocked();
    }

    @Override // com.bumptech.glide.request.BaseRequestOptions
    public final int hashCode() {
        return Util.hashCode(this.M, Util.hashCode(this.L, Util.hashCode(this.K, Util.hashCode(this.J, Util.hashCode(this.I, Util.hashCode(this.H, Util.hashCode(this.G, Util.hashCode(this.F, Util.hashCode(this.C, super.hashCode())))))))));
    }

    public final SingleRequest i(int i, int i2, Priority priority, TransitionOptions transitionOptions, BaseRequestOptions baseRequestOptions, RequestCoordinator requestCoordinator, RequestListener requestListener, Target target, Object obj, Executor executor) {
        Object obj2 = this.G;
        ArrayList arrayList = this.H;
        GlideContext glideContext = this.E;
        return SingleRequest.obtain(this.A, glideContext, obj, obj2, this.C, baseRequestOptions, i, i2, priority, target, requestListener, arrayList, requestCoordinator, glideContext.getEngine(), transitionOptions.a, executor);
    }

    public ViewTarget<ImageView, TranscodeType> into(ImageView imageView) {
        BaseRequestOptions baseRequestOptionsOptionalCenterCrop;
        Util.assertMainThread();
        Preconditions.checkNotNull(imageView);
        if (!isTransformationSet() && isTransformationAllowed() && imageView.getScaleType() != null) {
            switch (uk1.a[imageView.getScaleType().ordinal()]) {
                case 1:
                    baseRequestOptionsOptionalCenterCrop = mo14clone().optionalCenterCrop();
                    break;
                case 2:
                    baseRequestOptionsOptionalCenterCrop = mo14clone().optionalCenterInside();
                    break;
                case 3:
                case 4:
                case 5:
                    baseRequestOptionsOptionalCenterCrop = mo14clone().optionalFitCenter();
                    break;
                case 6:
                    baseRequestOptionsOptionalCenterCrop = mo14clone().optionalCenterInside();
                    break;
                default:
                    baseRequestOptionsOptionalCenterCrop = this;
                    break;
            }
        } else {
            baseRequestOptionsOptionalCenterCrop = this;
        }
        return (ViewTarget) into(this.E.buildImageViewTarget(imageView, this.C), null, baseRequestOptionsOptionalCenterCrop, Executors.mainThreadExecutor());
    }

    public RequestBuilder<TranscodeType> listener(RequestListener<TranscodeType> requestListener) {
        if (isAutoCloneEnabled()) {
            return mo14clone().listener(requestListener);
        }
        this.H = null;
        return addListener(requestListener);
    }

    @Override // 
    /* JADX INFO: renamed from: load, reason: merged with bridge method [inline-methods] */
    public RequestBuilder<TranscodeType> mo17load(Uri uri) {
        RequestBuilder<TranscodeType> requestBuilderH = h(uri);
        if (uri == null || !"android.resource".equals(uri.getScheme())) {
            return requestBuilderH;
        }
        Context context = this.A;
        return requestBuilderH.theme(context.getTheme()).signature(AndroidResourceSignature.obtain(context));
    }

    public Target<TranscodeType> preload(int i, int i2) {
        return into(PreloadTarget.obtain(this.B, i, i2));
    }

    public FutureTarget<TranscodeType> submit(int i, int i2) {
        RequestFutureTarget requestFutureTarget = new RequestFutureTarget(i, i2);
        return (FutureTarget) into(requestFutureTarget, requestFutureTarget, Executors.directExecutor());
    }

    public RequestBuilder<TranscodeType> thumbnail(List<RequestBuilder<TranscodeType>> list) {
        RequestBuilder<TranscodeType> requestBuilderThumbnail = null;
        if (list == null || list.isEmpty()) {
            return thumbnail((RequestBuilder) null);
        }
        for (int size = list.size() - 1; size >= 0; size--) {
            RequestBuilder<TranscodeType> requestBuilder = list.get(size);
            if (requestBuilder != null) {
                requestBuilderThumbnail = requestBuilderThumbnail == null ? requestBuilder : requestBuilder.thumbnail(requestBuilderThumbnail);
            }
        }
        return thumbnail(requestBuilderThumbnail);
    }

    public RequestBuilder<TranscodeType> transition(TransitionOptions<?, ? super TranscodeType> transitionOptions) {
        if (isAutoCloneEnabled()) {
            return mo14clone().transition(transitionOptions);
        }
        this.F = (TransitionOptions) Preconditions.checkNotNull(transitionOptions);
        this.L = false;
        return selfOrThrowIfLocked();
    }

    @Deprecated
    public FutureTarget<File> downloadOnly(int i, int i2) {
        return getDownloadOnlyRequest().submit(i, i2);
    }

    public Target<TranscodeType> preload() {
        return preload(Integer.MIN_VALUE, Integer.MIN_VALUE);
    }

    public FutureTarget<TranscodeType> submit() {
        return submit(Integer.MIN_VALUE, Integer.MIN_VALUE);
    }

    public RequestBuilder<TranscodeType> error(RequestBuilder<TranscodeType> requestBuilder) {
        if (isAutoCloneEnabled()) {
            return mo14clone().error((RequestBuilder) requestBuilder);
        }
        this.J = requestBuilder;
        return selfOrThrowIfLocked();
    }

    public RequestBuilder<TranscodeType> thumbnail(RequestBuilder<TranscodeType>... requestBuilderArr) {
        if (requestBuilderArr != null && requestBuilderArr.length != 0) {
            return thumbnail(Arrays.asList(requestBuilderArr));
        }
        return thumbnail((RequestBuilder) null);
    }

    @Override // 
    /* JADX INFO: renamed from: load, reason: merged with bridge method [inline-methods] */
    public RequestBuilder<TranscodeType> mo20load(Object obj) {
        return h(obj);
    }

    public RequestBuilder<TranscodeType> thumbnail(RequestBuilder<TranscodeType> requestBuilder) {
        if (isAutoCloneEnabled()) {
            return mo14clone().thumbnail(requestBuilder);
        }
        this.I = requestBuilder;
        return selfOrThrowIfLocked();
    }

    @Override // 
    /* JADX INFO: renamed from: load, reason: merged with bridge method [inline-methods] */
    public RequestBuilder<TranscodeType> mo15load(Bitmap bitmap) {
        return h(bitmap).apply(RequestOptions.diskCacheStrategyOf(DiskCacheStrategy.NONE));
    }

    @Override // 
    /* JADX INFO: renamed from: load, reason: merged with bridge method [inline-methods] */
    public RequestBuilder<TranscodeType> mo16load(Drawable drawable) {
        return h(drawable).apply(RequestOptions.diskCacheStrategyOf(DiskCacheStrategy.NONE));
    }

    @Override // 
    /* JADX INFO: renamed from: load, reason: merged with bridge method [inline-methods] */
    public RequestBuilder<TranscodeType> mo21load(String str) {
        return h(str);
    }

    @Deprecated
    public RequestBuilder<TranscodeType> thumbnail(float f) {
        if (isAutoCloneEnabled()) {
            return mo14clone().thumbnail(f);
        }
        if (f >= qf.HUE_RED && f <= 1.0f) {
            this.K = Float.valueOf(f);
            return selfOrThrowIfLocked();
        }
        jj1.h("sizeMultiplier must be between 0 and 1");
        return null;
    }

    @Override // 
    /* JADX INFO: renamed from: load, reason: merged with bridge method [inline-methods] */
    public RequestBuilder<TranscodeType> mo18load(File file) {
        return h(file);
    }

    @Override // 
    /* JADX INFO: renamed from: load, reason: merged with bridge method [inline-methods] */
    public RequestBuilder<TranscodeType> mo19load(Integer num) {
        RequestBuilder requestBuilderH = h(num);
        Context context = this.A;
        return requestBuilderH.theme(context.getTheme()).signature(AndroidResourceSignature.obtain(context));
    }

    @Override // 
    @Deprecated
    /* JADX INFO: renamed from: load, reason: merged with bridge method [inline-methods] */
    public RequestBuilder<TranscodeType> mo22load(URL url) {
        return h(url);
    }

    public RequestBuilder(Class<TranscodeType> cls, RequestBuilder<?> requestBuilder) {
        this(requestBuilder.D, requestBuilder.B, cls, requestBuilder.A);
        this.G = requestBuilder.G;
        this.M = requestBuilder.M;
        apply(requestBuilder);
    }

    @Override // 
    /* JADX INFO: renamed from: load, reason: merged with bridge method [inline-methods] */
    public RequestBuilder<TranscodeType> mo23load(byte[] bArr) {
        RequestBuilder<TranscodeType> requestBuilderH = h(bArr);
        if (!requestBuilderH.isDiskCacheStrategySet()) {
            requestBuilderH = requestBuilderH.apply(RequestOptions.diskCacheStrategyOf(DiskCacheStrategy.NONE));
        }
        return !requestBuilderH.isSkipMemoryCacheSet() ? requestBuilderH.apply(RequestOptions.skipMemoryCacheOf(true)) : requestBuilderH;
    }

    public <Y extends Target<TranscodeType>> Y into(Y y, RequestListener<TranscodeType> requestListener, Executor executor) {
        return (Y) into(y, requestListener, this, executor);
    }

    private <Y extends Target<TranscodeType>> Y into(Y y, RequestListener<TranscodeType> requestListener, BaseRequestOptions<?> baseRequestOptions, Executor executor) {
        Preconditions.checkNotNull(y);
        if (this.M) {
            Object obj = new Object();
            TransitionOptions transitionOptions = this.F;
            Request requestE = e(baseRequestOptions.getOverrideWidth(), baseRequestOptions.getOverrideHeight(), baseRequestOptions.getPriority(), transitionOptions, baseRequestOptions, null, requestListener, y, obj, executor);
            Request request = y.getRequest();
            if (requestE.isEquivalentTo(request) && (baseRequestOptions.isMemoryCacheable() || !request.isComplete())) {
                if (!((Request) Preconditions.checkNotNull(request)).isRunning()) {
                    request.begin();
                }
                return y;
            }
            this.B.clear((Target<?>) y);
            y.setRequest(requestE);
            RequestManager requestManager = this.B;
            synchronized (requestManager) {
                requestManager.d.track(y);
                requestManager.b.runRequest(requestE);
            }
            return y;
        }
        jj1.h("You must call #load() before calling #into()");
        return null;
    }

    public <Y extends Target<TranscodeType>> Y into(Y y) {
        return (Y) into(y, null, Executors.mainThreadExecutor());
    }

    @Deprecated
    public FutureTarget<TranscodeType> into(int i, int i2) {
        return submit(i, i2);
    }
}
