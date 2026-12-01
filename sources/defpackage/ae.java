package defpackage;

import android.os.Bundle;
import android.os.Handler;
import android.os.IBinder;
import android.view.View;
import android.widget.FrameLayout;
import androidx.media.MediaBrowserServiceCompat;
import androidx.media.h;
import androidx.media.m;
import com.google.android.gms.ads.admanager.AdManagerAdView;
import com.google.android.gms.ads.formats.OnAdManagerAdViewLoadedListener;
import com.google.android.gms.common.api.internal.LifecycleCallback;
import com.google.android.material.badge.BadgeDrawable;
import java.util.Iterator;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class ae implements Runnable {
    public final /* synthetic */ byte a;
    public Object b;
    public Object c;
    public Object d;

    public /* synthetic */ ae(Object obj, Object obj2, Object obj3, byte b) {
        this.a = b;
        this.d = obj;
        this.b = obj2;
        this.c = obj3;
    }

    @Override // java.lang.Runnable
    public final void run() {
        Object objCall = null;
        switch (this.a) {
            case 0:
                ((BadgeDrawable) this.d).updateBadgeCoordinates((View) this.b, (FrameLayout) this.c);
                break;
            case 1:
                m mVar = (m) this.d;
                MediaBrowserServiceCompat mediaBrowserServiceCompat = mVar.d;
                Iterator it = ((fb) mediaBrowserServiceCompat.e.keySet()).iterator();
                while (true) {
                    eb ebVar = (eb) it;
                    if (ebVar.hasNext()) {
                        mVar.d((h) mediaBrowserServiceCompat.e.get((IBinder) ebVar.next()), (String) this.b, (Bundle) this.c);
                    }
                    break;
                }
                break;
            case 2:
                try {
                    objCall = ((rb0) this.b).call();
                    break;
                } catch (Exception unused) {
                }
                ((Handler) this.d).post(new w23(this.c, objCall, (byte) 11));
                break;
            case 3:
                LifecycleCallback lifecycleCallback = (LifecycleCallback) this.b;
                wz2 wz2Var = (wz2) this.d;
                if (wz2Var.b > 0) {
                    Bundle bundle = wz2Var.c;
                    lifecycleCallback.onCreate(bundle != null ? bundle.getBundle((String) this.c) : null);
                }
                if (wz2Var.b >= 2) {
                    lifecycleCallback.onStart();
                }
                if (wz2Var.b >= 3) {
                    lifecycleCallback.onResume();
                }
                if (wz2Var.b >= 4) {
                    lifecycleCallback.onStop();
                }
                if (wz2Var.b >= 5) {
                    lifecycleCallback.onDestroy();
                }
                break;
            default:
                AdManagerAdView adManagerAdView = (AdManagerAdView) this.b;
                if (!adManagerAdView.b((yy2) this.c)) {
                    li3.e("Could not bind.");
                } else {
                    ((OnAdManagerAdViewLoadedListener) ((tr2) this.d).b).onAdManagerAdViewLoaded(adManagerAdView);
                }
                break;
        }
    }

    public /* synthetic */ ae() {
        this.a = (byte) 2;
    }
}
