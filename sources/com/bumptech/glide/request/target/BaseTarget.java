package com.bumptech.glide.request.target;

import android.graphics.drawable.Drawable;
import com.bumptech.glide.request.Request;
import com.bumptech.glide.request.transition.Transition;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
@Deprecated
public abstract class BaseTarget<Z> implements Target<Z> {
    public Request a;

    @Override // com.bumptech.glide.request.target.Target
    public Request getRequest() {
        return this.a;
    }

    @Override // com.bumptech.glide.request.target.Target
    public abstract /* synthetic */ void getSize(SizeReadyCallback sizeReadyCallback);

    @Override // com.bumptech.glide.request.target.Target
    public abstract /* synthetic */ void onResourceReady(Object obj, Transition transition);

    @Override // com.bumptech.glide.request.target.Target
    public abstract /* synthetic */ void removeCallback(SizeReadyCallback sizeReadyCallback);

    @Override // com.bumptech.glide.request.target.Target
    public void setRequest(Request request) {
        this.a = request;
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
    public void onLoadCleared(Drawable drawable) {
    }

    @Override // com.bumptech.glide.request.target.Target
    public void onLoadFailed(Drawable drawable) {
    }

    @Override // com.bumptech.glide.request.target.Target
    public void onLoadStarted(Drawable drawable) {
    }
}
