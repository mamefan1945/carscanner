package defpackage;

import android.content.res.Resources;
import android.graphics.Bitmap;
import android.graphics.drawable.Drawable;
import android.net.Uri;
import com.bumptech.glide.Priority;
import com.bumptech.glide.RequestBuilder;
import com.bumptech.glide.TransitionOptions;
import com.bumptech.glide.load.DecodeFormat;
import com.bumptech.glide.load.Key;
import com.bumptech.glide.load.Option;
import com.bumptech.glide.load.Transformation;
import com.bumptech.glide.load.engine.DiskCacheStrategy;
import com.bumptech.glide.load.resource.bitmap.DownsampleStrategy;
import com.bumptech.glide.request.BaseRequestOptions;
import com.bumptech.glide.request.RequestListener;
import java.io.File;
import java.net.URL;
import java.util.List;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class qg0 extends RequestBuilder {
    @Override // com.bumptech.glide.RequestBuilder
    public final RequestBuilder addListener(RequestListener requestListener) {
        return (qg0) super.addListener(requestListener);
    }

    @Override // com.bumptech.glide.RequestBuilder, com.bumptech.glide.request.BaseRequestOptions
    public final BaseRequestOptions apply(BaseRequestOptions baseRequestOptions) {
        return (qg0) super.apply(baseRequestOptions);
    }

    @Override // com.bumptech.glide.request.BaseRequestOptions
    public final BaseRequestOptions autoClone() {
        return (qg0) super.autoClone();
    }

    @Override // com.bumptech.glide.request.BaseRequestOptions
    public final BaseRequestOptions centerCrop() {
        return (qg0) super.centerCrop();
    }

    @Override // com.bumptech.glide.request.BaseRequestOptions
    public final BaseRequestOptions centerInside() {
        return (qg0) super.centerInside();
    }

    @Override // com.bumptech.glide.request.BaseRequestOptions
    public final BaseRequestOptions circleCrop() {
        return (qg0) super.circleCrop();
    }

    @Override // com.bumptech.glide.RequestBuilder, com.bumptech.glide.request.BaseRequestOptions
    /* JADX INFO: renamed from: clone */
    public final BaseRequestOptions mo14clone() {
        return (qg0) super.mo14clone();
    }

    @Override // com.bumptech.glide.RequestBuilder
    /* JADX INFO: renamed from: d */
    public final RequestBuilder apply(BaseRequestOptions baseRequestOptions) {
        return (qg0) super.apply(baseRequestOptions);
    }

    @Override // com.bumptech.glide.request.BaseRequestOptions
    public final BaseRequestOptions decode(Class cls) {
        return (qg0) super.decode(cls);
    }

    @Override // com.bumptech.glide.request.BaseRequestOptions
    public final BaseRequestOptions disallowHardwareConfig() {
        return (qg0) super.disallowHardwareConfig();
    }

    @Override // com.bumptech.glide.request.BaseRequestOptions
    public final BaseRequestOptions diskCacheStrategy(DiskCacheStrategy diskCacheStrategy) {
        return (qg0) super.diskCacheStrategy(diskCacheStrategy);
    }

    @Override // com.bumptech.glide.request.BaseRequestOptions
    public final BaseRequestOptions dontAnimate() {
        return (qg0) super.dontAnimate();
    }

    @Override // com.bumptech.glide.request.BaseRequestOptions
    public final BaseRequestOptions dontTransform() {
        return (qg0) super.dontTransform();
    }

    @Override // com.bumptech.glide.request.BaseRequestOptions
    public final BaseRequestOptions downsample(DownsampleStrategy downsampleStrategy) {
        return (qg0) super.downsample(downsampleStrategy);
    }

    @Override // com.bumptech.glide.request.BaseRequestOptions
    public final BaseRequestOptions encodeFormat(Bitmap.CompressFormat compressFormat) {
        return (qg0) super.encodeFormat(compressFormat);
    }

    @Override // com.bumptech.glide.request.BaseRequestOptions
    public final BaseRequestOptions encodeQuality(int i) {
        return (qg0) super.encodeQuality(i);
    }

    @Override // com.bumptech.glide.request.BaseRequestOptions
    public final BaseRequestOptions error(Drawable drawable) {
        return (qg0) super.error(drawable);
    }

    @Override // com.bumptech.glide.RequestBuilder
    /* JADX INFO: renamed from: f */
    public final RequestBuilder mo14clone() {
        return (qg0) super.mo14clone();
    }

    @Override // com.bumptech.glide.request.BaseRequestOptions
    public final BaseRequestOptions fallback(Drawable drawable) {
        return (qg0) super.fallback(drawable);
    }

    @Override // com.bumptech.glide.request.BaseRequestOptions
    public final BaseRequestOptions fitCenter() {
        return (qg0) super.fitCenter();
    }

    @Override // com.bumptech.glide.request.BaseRequestOptions
    public final BaseRequestOptions format(DecodeFormat decodeFormat) {
        return (qg0) super.format(decodeFormat);
    }

    @Override // com.bumptech.glide.request.BaseRequestOptions
    public final BaseRequestOptions frame(long j) {
        return (qg0) super.frame(j);
    }

    @Override // com.bumptech.glide.RequestBuilder
    public final RequestBuilder getDownloadOnlyRequest() {
        return (qg0) super.apply(RequestBuilder.DOWNLOAD_ONLY_OPTIONS);
    }

    @Override // com.bumptech.glide.RequestBuilder
    public final RequestBuilder listener(RequestListener requestListener) {
        return (qg0) super.listener(requestListener);
    }

    @Override // com.bumptech.glide.RequestBuilder
    /* JADX INFO: renamed from: load */
    public final RequestBuilder mo20load(Object obj) {
        return (qg0) super.mo20load(obj);
    }

    @Override // com.bumptech.glide.request.BaseRequestOptions
    public final BaseRequestOptions lock() {
        return (qg0) super.lock();
    }

    @Override // com.bumptech.glide.request.BaseRequestOptions
    public final BaseRequestOptions onlyRetrieveFromCache(boolean z) {
        return (qg0) super.onlyRetrieveFromCache(z);
    }

    @Override // com.bumptech.glide.request.BaseRequestOptions
    public final BaseRequestOptions optionalCenterCrop() {
        return (qg0) super.optionalCenterCrop();
    }

    @Override // com.bumptech.glide.request.BaseRequestOptions
    public final BaseRequestOptions optionalCenterInside() {
        return (qg0) super.optionalCenterInside();
    }

    @Override // com.bumptech.glide.request.BaseRequestOptions
    public final BaseRequestOptions optionalCircleCrop() {
        return (qg0) super.optionalCircleCrop();
    }

    @Override // com.bumptech.glide.request.BaseRequestOptions
    public final BaseRequestOptions optionalFitCenter() {
        return (qg0) super.optionalFitCenter();
    }

    @Override // com.bumptech.glide.request.BaseRequestOptions
    public final BaseRequestOptions optionalTransform(Transformation transformation) {
        return (qg0) super.optionalTransform(transformation);
    }

    @Override // com.bumptech.glide.request.BaseRequestOptions
    public final BaseRequestOptions override(int i, int i2) {
        return (qg0) super.override(i, i2);
    }

    @Override // com.bumptech.glide.request.BaseRequestOptions
    public final BaseRequestOptions placeholder(Drawable drawable) {
        return (qg0) super.placeholder(drawable);
    }

    @Override // com.bumptech.glide.request.BaseRequestOptions
    public final BaseRequestOptions priority(Priority priority) {
        return (qg0) super.priority(priority);
    }

    @Override // com.bumptech.glide.request.BaseRequestOptions
    public final BaseRequestOptions set(Option option, Object obj) {
        return (qg0) super.set(option, obj);
    }

    @Override // com.bumptech.glide.request.BaseRequestOptions
    public final BaseRequestOptions signature(Key key) {
        return (qg0) super.signature(key);
    }

    @Override // com.bumptech.glide.request.BaseRequestOptions
    public final BaseRequestOptions sizeMultiplier(float f) {
        return (qg0) super.sizeMultiplier(f);
    }

    @Override // com.bumptech.glide.request.BaseRequestOptions
    public final BaseRequestOptions skipMemoryCache(boolean z) {
        return (qg0) super.skipMemoryCache(z);
    }

    @Override // com.bumptech.glide.request.BaseRequestOptions
    public final BaseRequestOptions theme(Resources.Theme theme) {
        return (qg0) super.theme(theme);
    }

    @Override // com.bumptech.glide.RequestBuilder
    public final RequestBuilder thumbnail(RequestBuilder requestBuilder) {
        return (qg0) super.thumbnail(requestBuilder);
    }

    @Override // com.bumptech.glide.request.BaseRequestOptions
    public final BaseRequestOptions timeout(int i) {
        return (qg0) super.timeout(i);
    }

    @Override // com.bumptech.glide.request.BaseRequestOptions
    public final BaseRequestOptions transform(Transformation transformation) {
        return (qg0) super.transform((Transformation<Bitmap>) transformation);
    }

    @Override // com.bumptech.glide.request.BaseRequestOptions
    public final BaseRequestOptions transforms(Transformation[] transformationArr) {
        return (qg0) super.transforms(transformationArr);
    }

    @Override // com.bumptech.glide.RequestBuilder
    public final RequestBuilder transition(TransitionOptions transitionOptions) {
        return (qg0) super.transition(transitionOptions);
    }

    @Override // com.bumptech.glide.request.BaseRequestOptions
    public final BaseRequestOptions useAnimationPool(boolean z) {
        return (qg0) super.useAnimationPool(z);
    }

    @Override // com.bumptech.glide.request.BaseRequestOptions
    public final BaseRequestOptions useUnlimitedSourceGeneratorsPool(boolean z) {
        return (qg0) super.useUnlimitedSourceGeneratorsPool(z);
    }

    @Override // com.bumptech.glide.RequestBuilder, com.bumptech.glide.request.BaseRequestOptions
    /* JADX INFO: renamed from: clone */
    public final Object mo14clone() {
        return (qg0) super.mo14clone();
    }

    @Override // com.bumptech.glide.request.BaseRequestOptions
    public final BaseRequestOptions error(int i) {
        return (qg0) super.error(i);
    }

    @Override // com.bumptech.glide.request.BaseRequestOptions
    public final BaseRequestOptions fallback(int i) {
        return (qg0) super.fallback(i);
    }

    @Override // com.bumptech.glide.RequestBuilder
    /* JADX INFO: renamed from: load */
    public final Object mo20load(Object obj) {
        return (qg0) super.mo20load(obj);
    }

    @Override // com.bumptech.glide.request.BaseRequestOptions
    public final BaseRequestOptions optionalTransform(Class cls, Transformation transformation) {
        return (qg0) super.optionalTransform(cls, transformation);
    }

    @Override // com.bumptech.glide.request.BaseRequestOptions
    public final BaseRequestOptions override(int i) {
        return (qg0) super.override(i);
    }

    @Override // com.bumptech.glide.request.BaseRequestOptions
    public final BaseRequestOptions placeholder(int i) {
        return (qg0) super.placeholder(i);
    }

    @Override // com.bumptech.glide.RequestBuilder
    public final RequestBuilder thumbnail(RequestBuilder[] requestBuilderArr) {
        return (qg0) super.thumbnail(requestBuilderArr);
    }

    @Override // com.bumptech.glide.request.BaseRequestOptions
    public final BaseRequestOptions transform(Transformation[] transformationArr) {
        return (qg0) super.transform((Transformation<Bitmap>[]) transformationArr);
    }

    @Override // com.bumptech.glide.RequestBuilder
    public final RequestBuilder error(RequestBuilder requestBuilder) {
        return (qg0) super.error(requestBuilder);
    }

    @Override // com.bumptech.glide.RequestBuilder
    /* JADX INFO: renamed from: load */
    public final RequestBuilder mo15load(Bitmap bitmap) {
        return (qg0) super.mo15load(bitmap);
    }

    @Override // com.bumptech.glide.RequestBuilder
    public final RequestBuilder thumbnail(List list) {
        return (qg0) super.thumbnail(list);
    }

    @Override // com.bumptech.glide.request.BaseRequestOptions
    public final BaseRequestOptions transform(Class cls, Transformation transformation) {
        return (qg0) super.transform(cls, transformation);
    }

    @Override // com.bumptech.glide.RequestBuilder
    public final RequestBuilder error(Object obj) {
        return (qg0) super.error(obj);
    }

    @Override // com.bumptech.glide.RequestBuilder
    /* JADX INFO: renamed from: load */
    public final Object mo15load(Bitmap bitmap) {
        return (qg0) super.mo15load(bitmap);
    }

    @Override // com.bumptech.glide.RequestBuilder
    public final RequestBuilder thumbnail(float f) {
        return (qg0) super.thumbnail(f);
    }

    @Override // com.bumptech.glide.RequestBuilder
    /* JADX INFO: renamed from: load */
    public final RequestBuilder mo16load(Drawable drawable) {
        return (qg0) super.mo16load(drawable);
    }

    @Override // com.bumptech.glide.RequestBuilder
    /* JADX INFO: renamed from: load */
    public final Object mo16load(Drawable drawable) {
        return (qg0) super.mo16load(drawable);
    }

    @Override // com.bumptech.glide.RequestBuilder
    /* JADX INFO: renamed from: load */
    public final RequestBuilder mo21load(String str) {
        return (qg0) super.mo21load(str);
    }

    @Override // com.bumptech.glide.RequestBuilder
    /* JADX INFO: renamed from: load */
    public final Object mo21load(String str) {
        return (qg0) super.mo21load(str);
    }

    @Override // com.bumptech.glide.RequestBuilder
    /* JADX INFO: renamed from: load */
    public final RequestBuilder mo17load(Uri uri) {
        return (qg0) super.mo17load(uri);
    }

    @Override // com.bumptech.glide.RequestBuilder
    /* JADX INFO: renamed from: load */
    public final Object mo17load(Uri uri) {
        return (qg0) super.mo17load(uri);
    }

    @Override // com.bumptech.glide.RequestBuilder
    /* JADX INFO: renamed from: load */
    public final RequestBuilder mo18load(File file) {
        return (qg0) super.mo18load(file);
    }

    @Override // com.bumptech.glide.RequestBuilder
    /* JADX INFO: renamed from: load */
    public final Object mo18load(File file) {
        return (qg0) super.mo18load(file);
    }

    @Override // com.bumptech.glide.RequestBuilder
    /* JADX INFO: renamed from: load */
    public final RequestBuilder mo19load(Integer num) {
        return (qg0) super.mo19load(num);
    }

    @Override // com.bumptech.glide.RequestBuilder
    /* JADX INFO: renamed from: load */
    public final Object mo19load(Integer num) {
        return (qg0) super.mo19load(num);
    }

    @Override // com.bumptech.glide.RequestBuilder
    /* JADX INFO: renamed from: load */
    public final RequestBuilder mo22load(URL url) {
        return (qg0) super.mo22load(url);
    }

    @Override // com.bumptech.glide.RequestBuilder
    /* JADX INFO: renamed from: load */
    public final Object mo22load(URL url) {
        return (qg0) super.mo22load(url);
    }

    @Override // com.bumptech.glide.RequestBuilder
    /* JADX INFO: renamed from: load */
    public final RequestBuilder mo23load(byte[] bArr) {
        return (qg0) super.mo23load(bArr);
    }

    @Override // com.bumptech.glide.RequestBuilder
    /* JADX INFO: renamed from: load */
    public final Object mo23load(byte[] bArr) {
        return (qg0) super.mo23load(bArr);
    }
}
