package androidx.car.app.utils;

import android.graphics.Rect;
import defpackage.rk1;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final /* synthetic */ class d implements rk1 {
    public final /* synthetic */ byte a;
    public final /* synthetic */ RemoteUtils$SurfaceCallbackStub b;
    public final /* synthetic */ Rect c;

    public /* synthetic */ d(RemoteUtils$SurfaceCallbackStub remoteUtils$SurfaceCallbackStub, Rect rect, byte b) {
        this.a = b;
        this.b = remoteUtils$SurfaceCallbackStub;
        this.c = rect;
    }

    @Override // defpackage.rk1
    public final Object a() {
        byte b = this.a;
        Rect rect = this.c;
        RemoteUtils$SurfaceCallbackStub remoteUtils$SurfaceCallbackStub = this.b;
        switch (b) {
            case 0:
                return remoteUtils$SurfaceCallbackStub.lambda$onVisibleAreaChanged$1(rect);
            default:
                return remoteUtils$SurfaceCallbackStub.lambda$onStableAreaChanged$2(rect);
        }
    }
}
