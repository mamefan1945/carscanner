package defpackage;

import android.content.Context;
import android.graphics.drawable.Drawable;
import com.bumptech.glide.RequestBuilder;
import com.bumptech.glide.request.target.CustomTarget;
import com.bumptech.glide.request.transition.Transition;
import com.microsoft.maui.ImageLoaderCallback;
import com.microsoft.maui.PlatformLogger;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public final class xx0 extends CustomTarget {
    public static final PlatformLogger h = new PlatformLogger("MauiCustomTarget");
    public final Context d;
    public final ImageLoaderCallback e;
    public final String f;
    public boolean g = false;

    public xx0(Context context, ImageLoaderCallback imageLoaderCallback, Object obj) {
        this.d = context;
        this.e = imageLoaderCallback;
        if (!h.isVerboseLoggable || obj == null) {
            this.f = null;
        } else {
            this.f = obj.toString();
        }
    }

    public final void a(RequestBuilder requestBuilder) {
        requestBuilder.into(this);
    }

    @Override // com.bumptech.glide.request.target.CustomTarget, com.bumptech.glide.request.target.Target
    public final void onLoadCleared(Drawable drawable) {
        PlatformLogger platformLogger = h;
        if (platformLogger.isVerboseLoggable) {
            platformLogger.v("onLoadCleared: " + this.f);
        }
    }

    @Override // com.bumptech.glide.request.target.CustomTarget, com.bumptech.glide.request.target.Target
    public final void onLoadFailed(Drawable drawable) {
        if (this.g) {
            return;
        }
        this.g = true;
        PlatformLogger platformLogger = h;
        if (platformLogger.isVerboseLoggable) {
            platformLogger.v("onLoadFailed: " + this.f);
        }
        this.e.onComplete(Boolean.FALSE, drawable, null);
    }

    @Override // com.bumptech.glide.request.target.CustomTarget, com.bumptech.glide.request.target.Target
    public final void onResourceReady(Object obj, Transition transition) {
        Drawable drawable = (Drawable) obj;
        if (this.g) {
            return;
        }
        this.g = true;
        PlatformLogger platformLogger = h;
        if (platformLogger.isVerboseLoggable) {
            platformLogger.v("onResourceReady: " + this.f);
        }
        this.e.onComplete(Boolean.TRUE, drawable, new wx0(this, (byte) 0));
    }
}
