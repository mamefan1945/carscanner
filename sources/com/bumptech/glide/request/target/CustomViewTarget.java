package com.bumptech.glide.request.target;

import android.graphics.drawable.Drawable;
import android.view.View;
import android.view.ViewGroup;
import android.view.ViewTreeObserver;
import com.bumptech.glide.request.Request;
import com.bumptech.glide.request.transition.Transition;
import com.bumptech.glide.util.Preconditions;
import defpackage.av;
import defpackage.bv;
import defpackage.jj1;
import defpackage.mk;
import defpackage.ng1;
import java.util.ArrayList;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public abstract class CustomViewTarget<T extends View, Z> implements Target<Z> {
    public static final int e = ng1.glide_custom_view_target_tag;
    public final bv a;
    public mk b;
    public boolean c;
    public boolean d;
    protected final T view;

    public CustomViewTarget(T t) {
        this.view = (T) Preconditions.checkNotNull(t);
        this.a = new bv(t);
    }

    public final CustomViewTarget<T, Z> clearOnDetach() {
        if (this.b == null) {
            mk mkVar = new mk(this, (byte) 1);
            this.b = mkVar;
            if (!this.d) {
                this.view.addOnAttachStateChangeListener(mkVar);
                this.d = true;
                return this;
            }
        }
        return this;
    }

    @Override // com.bumptech.glide.request.target.Target
    public final Request getRequest() {
        Object tag = this.view.getTag(e);
        if (tag != null) {
            if (tag instanceof Request) {
                return (Request) tag;
            }
            jj1.h("You must not pass non-R.id ids to setTag(id)");
        }
        return null;
    }

    @Override // com.bumptech.glide.request.target.Target
    public final void getSize(SizeReadyCallback sizeReadyCallback) {
        bv bvVar = this.a;
        ArrayList arrayList = bvVar.b;
        View view = bvVar.a;
        int paddingRight = view.getPaddingRight() + view.getPaddingLeft();
        ViewGroup.LayoutParams layoutParams = view.getLayoutParams();
        int iA = bvVar.a(view.getWidth(), layoutParams != null ? layoutParams.width : 0, paddingRight);
        int paddingBottom = view.getPaddingBottom() + view.getPaddingTop();
        ViewGroup.LayoutParams layoutParams2 = view.getLayoutParams();
        int iA2 = bvVar.a(view.getHeight(), layoutParams2 != null ? layoutParams2.height : 0, paddingBottom);
        if ((iA > 0 || iA == Integer.MIN_VALUE) && (iA2 > 0 || iA2 == Integer.MIN_VALUE)) {
            sizeReadyCallback.onSizeReady(iA, iA2);
            return;
        }
        if (!arrayList.contains(sizeReadyCallback)) {
            arrayList.add(sizeReadyCallback);
        }
        if (bvVar.d == null) {
            ViewTreeObserver viewTreeObserver = view.getViewTreeObserver();
            av avVar = new av(bvVar);
            bvVar.d = avVar;
            viewTreeObserver.addOnPreDrawListener(avVar);
        }
    }

    public final T getView() {
        return this.view;
    }

    @Override // com.bumptech.glide.request.target.Target
    public final void onLoadCleared(Drawable drawable) {
        mk mkVar;
        bv bvVar = this.a;
        ViewTreeObserver viewTreeObserver = bvVar.a.getViewTreeObserver();
        if (viewTreeObserver.isAlive()) {
            viewTreeObserver.removeOnPreDrawListener(bvVar.d);
        }
        bvVar.d = null;
        bvVar.b.clear();
        onResourceCleared(drawable);
        if (this.c || (mkVar = this.b) == null || !this.d) {
            return;
        }
        this.view.removeOnAttachStateChangeListener(mkVar);
        this.d = false;
    }

    @Override // com.bumptech.glide.request.target.Target
    public abstract /* synthetic */ void onLoadFailed(Drawable drawable);

    @Override // com.bumptech.glide.request.target.Target
    public final void onLoadStarted(Drawable drawable) {
        mk mkVar = this.b;
        if (mkVar != null && !this.d) {
            this.view.addOnAttachStateChangeListener(mkVar);
            this.d = true;
        }
        onResourceLoading(drawable);
    }

    public abstract void onResourceCleared(Drawable drawable);

    @Override // com.bumptech.glide.request.target.Target
    public abstract /* synthetic */ void onResourceReady(Object obj, Transition transition);

    @Override // com.bumptech.glide.request.target.Target
    public final void removeCallback(SizeReadyCallback sizeReadyCallback) {
        this.a.b.remove(sizeReadyCallback);
    }

    @Override // com.bumptech.glide.request.target.Target
    public final void setRequest(Request request) {
        this.view.setTag(e, request);
    }

    public final String toString() {
        return "Target for: " + this.view;
    }

    public final CustomViewTarget<T, Z> waitForLayout() {
        this.a.c = true;
        return this;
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

    public void onResourceLoading(Drawable drawable) {
    }

    @Deprecated
    public final CustomViewTarget<T, Z> useTagId(int i) {
        return this;
    }
}
