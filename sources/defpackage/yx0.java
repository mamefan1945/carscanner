package defpackage;

import android.graphics.drawable.Drawable;
import android.widget.ImageView;
import com.bumptech.glide.RequestBuilder;
import com.bumptech.glide.request.target.CustomViewTarget;
import com.bumptech.glide.request.transition.Transition;
import com.microsoft.maui.ImageLoaderCallback;
import com.microsoft.maui.PlatformLogger;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class yx0 extends CustomViewTarget {
    public static final PlatformLogger i = new PlatformLogger("MauiCustomViewTarget");
    public static final int j = qg1.maui_custom_view_target_running_callbacks_tag;
    public final ImageLoaderCallback f;
    public final String g;
    public boolean h;

    public yx0(ImageView imageView, ImageLoaderCallback imageLoaderCallback, Object obj) {
        super(imageView);
        this.h = false;
        this.f = imageLoaderCallback;
        if (!i.isVerboseLoggable || obj == null) {
            this.g = null;
        } else {
            this.g = obj.toString();
        }
    }

    public final void a(RequestBuilder requestBuilder) {
        Object tag = ((ImageView) this.view).getTag(j);
        if (tag == null || !(tag instanceof Boolean) || !((Boolean) tag).booleanValue()) {
            requestBuilder.into(this);
            return;
        }
        PlatformLogger platformLogger = i;
        if (platformLogger.isVerboseLoggable) {
            platformLogger.v("defer load: " + this.g);
        }
        ((ImageView) this.view).post(new e8((Object) this, (Object) requestBuilder, (byte) 15));
    }

    public final void b(boolean z) {
        ((ImageView) this.view).setTag(j, Boolean.valueOf(z));
    }

    @Override // com.bumptech.glide.request.target.CustomViewTarget, com.bumptech.glide.request.target.Target
    public final void onLoadFailed(Drawable drawable) {
        if (this.h) {
            return;
        }
        this.h = true;
        PlatformLogger platformLogger = i;
        if (platformLogger.isVerboseLoggable) {
            platformLogger.v("onLoadFailed: " + this.g);
        }
        try {
            b(true);
            this.f.onComplete(Boolean.FALSE, drawable, null);
        } finally {
            b(false);
        }
    }

    @Override // com.bumptech.glide.request.target.CustomViewTarget
    public final void onResourceCleared(Drawable drawable) {
        PlatformLogger platformLogger = i;
        if (platformLogger.isVerboseLoggable) {
            platformLogger.v("onResourceCleared: " + this.g);
        }
        ((ImageView) this.view).setImageDrawable(drawable);
    }

    @Override // com.bumptech.glide.request.target.CustomViewTarget, com.bumptech.glide.request.target.Target
    public final void onResourceReady(Object obj, Transition transition) {
        Drawable drawable = (Drawable) obj;
        if (this.h) {
            return;
        }
        this.h = true;
        PlatformLogger platformLogger = i;
        if (platformLogger.isVerboseLoggable) {
            platformLogger.v("onResourceReady: " + this.g);
        }
        ((ImageView) this.view).setImageDrawable(drawable);
        try {
            b(true);
            this.f.onComplete(Boolean.TRUE, drawable, null);
        } finally {
            b(false);
        }
    }
}
