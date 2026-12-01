package androidx.car.app.utils;

import android.graphics.Rect;
import androidx.car.app.IOnDoneCallback;
import androidx.car.app.ISurfaceCallback;
import androidx.car.app.serialization.Bundleable;
import androidx.lifecycle.Lifecycle;
import defpackage.a02;
import defpackage.h22;
import defpackage.lu;
import defpackage.rk1;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
class RemoteUtils$SurfaceCallbackStub extends ISurfaceCallback.Stub {
    private final Lifecycle mLifecycle;
    private a02 mSurfaceCallback;

    public RemoteUtils$SurfaceCallbackStub(Lifecycle lifecycle, a02 a02Var) {
        this.mLifecycle = lifecycle;
        lifecycle.addObserver(new b(this));
    }

    public static /* synthetic */ a02 access$002(RemoteUtils$SurfaceCallbackStub remoteUtils$SurfaceCallbackStub, a02 a02Var) {
        remoteUtils$SurfaceCallbackStub.getClass();
        return a02Var;
    }

    /* JADX INFO: Access modifiers changed from: private */
    public /* synthetic */ Object lambda$onClick$7(float f, float f2) {
        return null;
    }

    /* JADX INFO: Access modifiers changed from: private */
    public /* synthetic */ Object lambda$onFling$5(float f, float f2) {
        return null;
    }

    /* JADX INFO: Access modifiers changed from: private */
    public /* synthetic */ Object lambda$onScale$6(float f, float f2, float f3) {
        return null;
    }

    /* JADX INFO: Access modifiers changed from: private */
    public /* synthetic */ Object lambda$onScroll$4(float f, float f2) {
        return null;
    }

    /* JADX INFO: Access modifiers changed from: private */
    public /* synthetic */ Object lambda$onStableAreaChanged$2(Rect rect) {
        return null;
    }

    /* JADX INFO: Access modifiers changed from: private */
    public /* synthetic */ Object lambda$onSurfaceAvailable$0(Bundleable bundleable) {
        return null;
    }

    /* JADX INFO: Access modifiers changed from: private */
    public /* synthetic */ Object lambda$onSurfaceDestroyed$3(Bundleable bundleable) {
        return null;
    }

    /* JADX INFO: Access modifiers changed from: private */
    public /* synthetic */ Object lambda$onVisibleAreaChanged$1(Rect rect) {
        return null;
    }

    @Override // androidx.car.app.ISurfaceCallback
    public void onClick(float f, float f2) {
        h22.b(new lu(this.mLifecycle, new c(this, f, f2, (byte) 0), "onClick"));
    }

    @Override // androidx.car.app.ISurfaceCallback
    public void onFling(float f, float f2) {
        h22.b(new lu(this.mLifecycle, new c(this, f, f2, (byte) 2), "onFling"));
    }

    @Override // androidx.car.app.ISurfaceCallback
    public void onScale(final float f, final float f2, final float f3) {
        h22.b(new lu(this.mLifecycle, new rk1() { // from class: androidx.car.app.utils.e
            @Override // defpackage.rk1
            public final Object a() {
                return this.a.lambda$onScale$6(f, f2, f3);
            }
        }, "onScale"));
    }

    @Override // androidx.car.app.ISurfaceCallback
    public void onScroll(float f, float f2) {
        h22.b(new lu(this.mLifecycle, new c(this, f, f2, (byte) 1), "onScroll"));
    }

    @Override // androidx.car.app.ISurfaceCallback
    public void onStableAreaChanged(Rect rect, IOnDoneCallback iOnDoneCallback) {
        f.c(this.mLifecycle, iOnDoneCallback, "onStableAreaChanged", new d(this, rect, (byte) 1));
    }

    @Override // androidx.car.app.ISurfaceCallback
    public void onSurfaceAvailable(Bundleable bundleable, IOnDoneCallback iOnDoneCallback) {
        f.c(this.mLifecycle, iOnDoneCallback, "onSurfaceAvailable", new a(this, bundleable, (byte) 1));
    }

    @Override // androidx.car.app.ISurfaceCallback
    public void onSurfaceDestroyed(Bundleable bundleable, IOnDoneCallback iOnDoneCallback) {
        f.c(this.mLifecycle, iOnDoneCallback, "onSurfaceDestroyed", new a(this, bundleable, (byte) 0));
    }

    @Override // androidx.car.app.ISurfaceCallback
    public void onVisibleAreaChanged(Rect rect, IOnDoneCallback iOnDoneCallback) {
        f.c(this.mLifecycle, iOnDoneCallback, "onVisibleAreaChanged", new d(this, rect, (byte) 0));
    }
}
