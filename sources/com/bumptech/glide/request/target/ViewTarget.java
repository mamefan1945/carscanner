package com.bumptech.glide.request.target;

import android.graphics.drawable.Drawable;
import android.view.View;
import android.view.ViewGroup;
import android.view.ViewTreeObserver;
import com.bumptech.glide.request.Request;
import com.bumptech.glide.request.transition.Transition;
import com.bumptech.glide.util.Preconditions;
import defpackage.av;
import defpackage.jd2;
import defpackage.jj1;
import defpackage.mk;
import defpackage.ng1;
import java.util.ArrayList;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
@Deprecated
public abstract class ViewTarget<T extends View, Z> extends BaseTarget<Z> {
    public static boolean f;
    public static int g = ng1.glide_custom_view_target_tag;
    public final jd2 b;
    public mk c;
    public boolean d;
    public boolean e;
    protected final T view;

    public ViewTarget(T t) {
        this.view = (T) Preconditions.checkNotNull(t);
        this.b = new jd2(t);
    }

    @Deprecated
    public static void setTagId(int i) {
        if (f) {
            jj1.h("You cannot set the tag id more than once or change the tag id after the first request has been made");
        } else {
            g = i;
        }
    }

    public final ViewTarget<T, Z> clearOnDetach() {
        if (this.c == null) {
            mk mkVar = new mk(this, (byte) 6);
            this.c = mkVar;
            if (!this.e) {
                this.view.addOnAttachStateChangeListener(mkVar);
                this.e = true;
                return this;
            }
        }
        return this;
    }

    @Override // com.bumptech.glide.request.target.BaseTarget, com.bumptech.glide.request.target.Target
    public final Request getRequest() {
        Object tag = this.view.getTag(g);
        if (tag != null) {
            if (tag instanceof Request) {
                return (Request) tag;
            }
            jj1.h("You must not call setTag() on a view Glide is targeting");
        }
        return null;
    }

    @Override // com.bumptech.glide.request.target.BaseTarget, com.bumptech.glide.request.target.Target
    public void getSize(SizeReadyCallback sizeReadyCallback) {
        jd2 jd2Var = this.b;
        ArrayList arrayList = jd2Var.b;
        View view = jd2Var.a;
        int paddingRight = view.getPaddingRight() + view.getPaddingLeft();
        ViewGroup.LayoutParams layoutParams = view.getLayoutParams();
        int iA = jd2Var.a(view.getWidth(), layoutParams != null ? layoutParams.width : 0, paddingRight);
        int paddingBottom = view.getPaddingBottom() + view.getPaddingTop();
        ViewGroup.LayoutParams layoutParams2 = view.getLayoutParams();
        int iA2 = jd2Var.a(view.getHeight(), layoutParams2 != null ? layoutParams2.height : 0, paddingBottom);
        if ((iA > 0 || iA == Integer.MIN_VALUE) && (iA2 > 0 || iA2 == Integer.MIN_VALUE)) {
            sizeReadyCallback.onSizeReady(iA, iA2);
            return;
        }
        if (!arrayList.contains(sizeReadyCallback)) {
            arrayList.add(sizeReadyCallback);
        }
        if (jd2Var.d == null) {
            ViewTreeObserver viewTreeObserver = view.getViewTreeObserver();
            av avVar = new av(jd2Var);
            jd2Var.d = avVar;
            viewTreeObserver.addOnPreDrawListener(avVar);
        }
    }

    public T getView() {
        return this.view;
    }

    @Override // com.bumptech.glide.request.target.BaseTarget, com.bumptech.glide.request.target.Target
    public void onLoadCleared(Drawable drawable) {
        mk mkVar;
        super.onLoadCleared(drawable);
        jd2 jd2Var = this.b;
        ViewTreeObserver viewTreeObserver = jd2Var.a.getViewTreeObserver();
        if (viewTreeObserver.isAlive()) {
            viewTreeObserver.removeOnPreDrawListener(jd2Var.d);
        }
        jd2Var.d = null;
        jd2Var.b.clear();
        if (this.d || (mkVar = this.c) == null || !this.e) {
            return;
        }
        this.view.removeOnAttachStateChangeListener(mkVar);
        this.e = false;
    }

    @Override // com.bumptech.glide.request.target.BaseTarget, com.bumptech.glide.request.target.Target
    public void onLoadStarted(Drawable drawable) {
        super.onLoadStarted(drawable);
        mk mkVar = this.c;
        if (mkVar == null || this.e) {
            return;
        }
        this.view.addOnAttachStateChangeListener(mkVar);
        this.e = true;
    }

    @Override // com.bumptech.glide.request.target.BaseTarget, com.bumptech.glide.request.target.Target
    public abstract /* synthetic */ void onResourceReady(Object obj, Transition transition);

    @Override // com.bumptech.glide.request.target.BaseTarget, com.bumptech.glide.request.target.Target
    public void removeCallback(SizeReadyCallback sizeReadyCallback) {
        this.b.b.remove(sizeReadyCallback);
    }

    @Override // com.bumptech.glide.request.target.BaseTarget, com.bumptech.glide.request.target.Target
    public final void setRequest(Request request) {
        f = true;
        this.view.setTag(g, request);
    }

    public final String toString() {
        return "Target for: " + this.view;
    }

    public final ViewTarget<T, Z> waitForLayout() {
        this.b.c = true;
        return this;
    }

    @Deprecated
    public ViewTarget(T t, boolean z) {
        this(t);
        if (z) {
            waitForLayout();
        }
    }
}
