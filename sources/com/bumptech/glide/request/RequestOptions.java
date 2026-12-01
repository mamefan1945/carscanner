package com.bumptech.glide.request;

import android.graphics.Bitmap;
import android.graphics.drawable.Drawable;
import com.bumptech.glide.Priority;
import com.bumptech.glide.load.DecodeFormat;
import com.bumptech.glide.load.Key;
import com.bumptech.glide.load.Option;
import com.bumptech.glide.load.Transformation;
import com.bumptech.glide.load.engine.DiskCacheStrategy;
import com.bumptech.glide.load.resource.bitmap.DownsampleStrategy;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public class RequestOptions extends BaseRequestOptions<RequestOptions> {
    public static RequestOptions A;
    public static RequestOptions B;
    public static RequestOptions C;
    public static RequestOptions D;
    public static RequestOptions E;
    public static RequestOptions F;
    public static RequestOptions G;
    public static RequestOptions H;

    public static RequestOptions bitmapTransform(Transformation<Bitmap> transformation) {
        return new RequestOptions().transform(transformation);
    }

    public static RequestOptions centerCropTransform() {
        RequestOptions requestOptions = E;
        if (requestOptions != null) {
            return requestOptions;
        }
        RequestOptions requestOptionsAutoClone = new RequestOptions().centerCrop().autoClone();
        E = requestOptionsAutoClone;
        return requestOptionsAutoClone;
    }

    public static RequestOptions centerInsideTransform() {
        RequestOptions requestOptions = D;
        if (requestOptions != null) {
            return requestOptions;
        }
        RequestOptions requestOptionsAutoClone = new RequestOptions().centerInside().autoClone();
        D = requestOptionsAutoClone;
        return requestOptionsAutoClone;
    }

    public static RequestOptions circleCropTransform() {
        RequestOptions requestOptions = F;
        if (requestOptions != null) {
            return requestOptions;
        }
        RequestOptions requestOptionsAutoClone = new RequestOptions().circleCrop().autoClone();
        F = requestOptionsAutoClone;
        return requestOptionsAutoClone;
    }

    public static RequestOptions decodeTypeOf(Class<?> cls) {
        return new RequestOptions().decode(cls);
    }

    public static RequestOptions diskCacheStrategyOf(DiskCacheStrategy diskCacheStrategy) {
        return new RequestOptions().diskCacheStrategy(diskCacheStrategy);
    }

    public static RequestOptions downsampleOf(DownsampleStrategy downsampleStrategy) {
        return new RequestOptions().downsample(downsampleStrategy);
    }

    public static RequestOptions encodeFormatOf(Bitmap.CompressFormat compressFormat) {
        return new RequestOptions().encodeFormat(compressFormat);
    }

    public static RequestOptions encodeQualityOf(int i) {
        return new RequestOptions().encodeQuality(i);
    }

    public static RequestOptions errorOf(Drawable drawable) {
        return new RequestOptions().error(drawable);
    }

    public static RequestOptions fitCenterTransform() {
        RequestOptions requestOptions = C;
        if (requestOptions != null) {
            return requestOptions;
        }
        RequestOptions requestOptionsAutoClone = new RequestOptions().fitCenter().autoClone();
        C = requestOptionsAutoClone;
        return requestOptionsAutoClone;
    }

    public static RequestOptions formatOf(DecodeFormat decodeFormat) {
        return new RequestOptions().format(decodeFormat);
    }

    public static RequestOptions frameOf(long j) {
        return new RequestOptions().frame(j);
    }

    public static RequestOptions noAnimation() {
        RequestOptions requestOptions = H;
        if (requestOptions != null) {
            return requestOptions;
        }
        RequestOptions requestOptionsAutoClone = new RequestOptions().dontAnimate().autoClone();
        H = requestOptionsAutoClone;
        return requestOptionsAutoClone;
    }

    public static RequestOptions noTransformation() {
        RequestOptions requestOptions = G;
        if (requestOptions != null) {
            return requestOptions;
        }
        RequestOptions requestOptionsAutoClone = new RequestOptions().dontTransform().autoClone();
        G = requestOptionsAutoClone;
        return requestOptionsAutoClone;
    }

    public static <T> RequestOptions option(Option<T> option, T t) {
        return new RequestOptions().set(option, t);
    }

    public static RequestOptions overrideOf(int i, int i2) {
        return new RequestOptions().override(i, i2);
    }

    public static RequestOptions placeholderOf(Drawable drawable) {
        return new RequestOptions().placeholder(drawable);
    }

    public static RequestOptions priorityOf(Priority priority) {
        return new RequestOptions().priority(priority);
    }

    public static RequestOptions signatureOf(Key key) {
        return new RequestOptions().signature(key);
    }

    public static RequestOptions sizeMultiplierOf(float f) {
        return new RequestOptions().sizeMultiplier(f);
    }

    public static RequestOptions skipMemoryCacheOf(boolean z) {
        if (z) {
            RequestOptions requestOptions = A;
            if (requestOptions != null) {
                return requestOptions;
            }
            RequestOptions requestOptionsAutoClone = new RequestOptions().skipMemoryCache(true).autoClone();
            A = requestOptionsAutoClone;
            return requestOptionsAutoClone;
        }
        RequestOptions requestOptions2 = B;
        if (requestOptions2 != null) {
            return requestOptions2;
        }
        RequestOptions requestOptionsAutoClone2 = new RequestOptions().skipMemoryCache(false).autoClone();
        B = requestOptionsAutoClone2;
        return requestOptionsAutoClone2;
    }

    public static RequestOptions timeoutOf(int i) {
        return new RequestOptions().timeout(i);
    }

    @Override // com.bumptech.glide.request.BaseRequestOptions
    public final boolean equals(Object obj) {
        return (obj instanceof RequestOptions) && super.equals(obj);
    }

    public static RequestOptions errorOf(int i) {
        return new RequestOptions().error(i);
    }

    public static RequestOptions overrideOf(int i) {
        return overrideOf(i, i);
    }

    public static RequestOptions placeholderOf(int i) {
        return new RequestOptions().placeholder(i);
    }
}
