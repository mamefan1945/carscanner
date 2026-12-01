package androidx.car.app.utils;

import androidx.car.app.serialization.Bundleable;
import defpackage.rk1;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final /* synthetic */ class a implements rk1 {
    public final /* synthetic */ byte a;
    public final /* synthetic */ RemoteUtils$SurfaceCallbackStub b;
    public final /* synthetic */ Bundleable c;

    public /* synthetic */ a(RemoteUtils$SurfaceCallbackStub remoteUtils$SurfaceCallbackStub, Bundleable bundleable, byte b) {
        this.a = b;
        this.b = remoteUtils$SurfaceCallbackStub;
        this.c = bundleable;
    }

    @Override // defpackage.rk1
    public final Object a() {
        byte b = this.a;
        Bundleable bundleable = this.c;
        RemoteUtils$SurfaceCallbackStub remoteUtils$SurfaceCallbackStub = this.b;
        switch (b) {
            case 0:
                return remoteUtils$SurfaceCallbackStub.lambda$onSurfaceDestroyed$3(bundleable);
            default:
                return remoteUtils$SurfaceCallbackStub.lambda$onSurfaceAvailable$0(bundleable);
        }
    }
}
