package com.bumptech.glide.request.target;

import android.graphics.drawable.Drawable;
import com.bumptech.glide.request.Request;
import com.bumptech.glide.request.transition.Transition;
import com.bumptech.glide.util.Util;
import defpackage.b2;
import defpackage.jj1;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public abstract class CustomTarget<T> implements Target<T> {
    public final int a;
    public final int b;
    public Request c;

    public CustomTarget(int i, int i2) {
        if (!Util.isValidDimensions(i, i2)) {
            jj1.h(b2.l(i, "Width and height must both be > 0 or Target#SIZE_ORIGINAL, but given width: ", " and height: ", i2));
            throw null;
        }
        this.a = i;
        this.b = i2;
    }

    @Override // com.bumptech.glide.request.target.Target
    public final Request getRequest() {
        return this.c;
    }

    @Override // com.bumptech.glide.request.target.Target
    public final void getSize(SizeReadyCallback sizeReadyCallback) {
        sizeReadyCallback.onSizeReady(this.a, this.b);
    }

    @Override // com.bumptech.glide.request.target.Target
    public abstract /* synthetic */ void onLoadCleared(Drawable drawable);

    @Override // com.bumptech.glide.request.target.Target
    public abstract /* synthetic */ void onResourceReady(Object obj, Transition transition);

    @Override // com.bumptech.glide.request.target.Target
    public final void setRequest(Request request) {
        this.c = request;
    }

    @Override // com.bumptech.glide.manager.LifecycleListener
    public void onDestroy() {
    }

    @Override // com.bumptech.glide.manager.LifecycleListener
    public void onStart() {
    }

    @Override // com.bumptech.glide.manager.LifecycleListener
    public void onStop() {
    }

    @Override // com.bumptech.glide.request.target.Target
    public void onLoadFailed(Drawable drawable) {
    }

    @Override // com.bumptech.glide.request.target.Target
    public void onLoadStarted(Drawable drawable) {
    }

    @Override // com.bumptech.glide.request.target.Target
    public final void removeCallback(SizeReadyCallback sizeReadyCallback) {
    }

    public CustomTarget() {
        this(Integer.MIN_VALUE, Integer.MIN_VALUE);
    }
}
