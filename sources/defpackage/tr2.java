package defpackage;

import android.os.Bundle;
import android.os.RemoteException;
import android.text.TextUtils;
import com.google.android.gms.ads.MuteThisAdListener;
import com.google.android.gms.ads.OnPaidEventListener;
import com.google.android.gms.ads.formats.OnAdManagerAdViewLoadedListener;
import com.google.android.gms.ads.mediation.rtb.RtbAdapter;
import com.google.android.gms.ads.preload.PreloadCallback;
import com.google.android.gms.ads.rewarded.OnAdMetadataChangedListener;
import com.google.android.gms.dynamic.IObjectWrapper;
import com.google.android.gms.measurement.api.AppMeasurementSdk;
import java.util.Iterator;
import org.json.JSONException;
import org.json.JSONObject;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class tr2 extends rq2 {
    public final /* synthetic */ byte a = 5;
    public final Object b;

    public tr2(OnPaidEventListener onPaidEventListener) {
        super("com.google.android.gms.ads.internal.client.IOnPaidEventListener");
        this.b = onPaidEventListener;
    }

    public static final void j1(String str) throws RemoteException {
        li3.e("Server parameters: ".concat(String.valueOf(str)));
        try {
            new Bundle();
            if (str != null) {
                JSONObject jSONObject = new JSONObject(str);
                Bundle bundle = new Bundle();
                Iterator<String> itKeys = jSONObject.keys();
                while (itKeys.hasNext()) {
                    String next = itKeys.next();
                    bundle.putString(next, jSONObject.getString(next));
                }
            }
        } catch (JSONException e) {
            li3.d("", e);
            ui2.h();
        }
    }

    public static final void k1(oh3 oh3Var) {
        if (oh3Var.zzf) {
            return;
        }
        ea3 ea3Var = is2.e.a;
        ea3.l();
    }

    public static final void l1(String str, oh3 oh3Var) {
        String str2 = oh3Var.zzu;
        try {
            new JSONObject(str).getString("max_ad_content_rating");
        } catch (JSONException unused) {
        }
    }

    /* JADX WARN: Can't fix incorrect switch cases order, some code will duplicate */
    /* JADX WARN: Code restructure failed: missing block: B:169:0x0519, code lost:
    
        if (r0.equals("rewarded_interstitial") != false) goto L192;
     */
    /* JADX WARN: Code restructure failed: missing block: B:174:0x0534, code lost:
    
        if (((java.lang.Boolean) defpackage.rs2.d.c.a(defpackage.ns2.zzlL)).booleanValue() != false) goto L192;
     */
    /* JADX WARN: Code restructure failed: missing block: B:179:0x053f, code lost:
    
        if (r0.equals("app_open") != false) goto L192;
     */
    /* JADX WARN: Code restructure failed: missing block: B:182:0x0548, code lost:
    
        if (r0.equals("interstitial") != false) goto L192;
     */
    /* JADX WARN: Code restructure failed: missing block: B:185:0x0551, code lost:
    
        if (r0.equals("rewarded") != false) goto L192;
     */
    /* JADX WARN: Code restructure failed: missing block: B:188:0x055a, code lost:
    
        if (r0.equals("native") != false) goto L192;
     */
    /* JADX WARN: Code restructure failed: missing block: B:191:0x0563, code lost:
    
        if (r0.equals("banner") != false) goto L192;
     */
    /* JADX WARN: Code restructure failed: missing block: B:192:0x0565, code lost:
    
        new java.util.ArrayList().add(new defpackage.gz0());
        r4 = (android.content.Context) defpackage.m81.l1(r1);
        new com.google.android.gms.ads.AdSize(r3.zze, r3.zzb, r3.zza);
        r14.collectSignals(new defpackage.sn1(), r2);
     */
    /* JADX WARN: Code restructure failed: missing block: B:193:0x0589, code lost:
    
        r19.writeNoException();
     */
    /* JADX WARN: Code restructure failed: missing block: B:382:?, code lost:
    
        return true;
     */
    /* JADX WARN: Failed to restore switch over string. Please report as a decompilation issue */
    /* JADX WARN: Multi-variable type inference failed */
    @Override // defpackage.rq2
    /*
        Code decompiled incorrectly, please refer to instructions dump.
        To view partially-correct code enable 'Show inconsistent code' option in preferences
    */
    public final boolean g1(int r17, android.os.Parcel r18, android.os.Parcel r19) throws android.os.RemoteException {
        /*
            Method dump skipped, instruction units count: 2682
            To view this dump change 'Code comments level' option to 'DEBUG'
        */
        throw new UnsupportedOperationException("Method not decompiled: defpackage.tr2.g1(int, android.os.Parcel, android.os.Parcel):boolean");
    }

    public void h1(String str, oh3 oh3Var, IObjectWrapper iObjectWrapper, hw2 hw2Var, tv2 tv2Var) throws RemoteException {
        RtbAdapter rtbAdapter = (RtbAdapter) this.b;
        try {
            rw2 rw2Var = new rw2(hw2Var, (byte) 0);
            j1(str);
            i1(oh3Var);
            k1(oh3Var);
            l1(str, oh3Var);
            rtbAdapter.loadRtbNativeAdMapper(new jz0(), rw2Var);
        } catch (Throwable th) {
            li3.d("Adapter failed to render native ad.", th);
            aj2.y(iObjectWrapper, th, "adapter.loadRtbNativeAdMapper");
            String message = th.getMessage();
            if (TextUtils.isEmpty(message) || !message.equals("Method is not found")) {
                ui2.h();
                return;
            }
            try {
                rw2 rw2Var2 = new rw2(hw2Var, (byte) 1);
                j1(str);
                i1(oh3Var);
                k1(oh3Var);
                l1(str, oh3Var);
                rtbAdapter.loadRtbNativeAd(new jz0(), rw2Var2);
            } catch (Throwable th2) {
                li3.d("Adapter failed to render native ad.", th2);
                aj2.y(iObjectWrapper, th2, "adapter.loadRtbNativeAd");
                ui2.h();
            }
        }
    }

    public void i1(oh3 oh3Var) {
        Bundle bundle = oh3Var.zzm;
        if (bundle == null || bundle.getBundle(((RtbAdapter) this.b).getClass().getName()) == null) {
            new Bundle();
        }
    }

    public tr2(MuteThisAdListener muteThisAdListener) {
        super("com.google.android.gms.ads.internal.client.IMuteThisAdListener");
        this.b = muteThisAdListener;
    }

    public tr2(OnAdManagerAdViewLoadedListener onAdManagerAdViewLoadedListener) {
        super("com.google.android.gms.ads.internal.formats.client.IOnPublisherAdViewLoadedListener");
        this.b = onAdManagerAdViewLoadedListener;
    }

    public tr2(RtbAdapter rtbAdapter) {
        super("com.google.android.gms.ads.internal.mediation.client.rtb.IRtbAdapter");
        this.b = rtbAdapter;
    }

    public tr2(OnAdMetadataChangedListener onAdMetadataChangedListener) {
        super("com.google.android.gms.ads.internal.client.IOnAdMetadataChangedListener");
        this.b = onAdMetadataChangedListener;
    }

    public tr2(AppMeasurementSdk appMeasurementSdk) {
        super("com.google.android.gms.ads.measurement.IAppMeasurementProxy");
        this.b = appMeasurementSdk;
    }

    public tr2(sl2 sl2Var) {
        super("com.google.android.gms.ads.internal.mediation.client.IUnifiedNativeAdMapper");
        this.b = sl2Var;
    }

    public tr2(yr2 yr2Var) {
        super("com.google.android.gms.ads.internal.client.IAdClickListener");
        this.b = yr2Var;
    }

    /* JADX WARN: 'super' call moved to the top of the method (can break code semantics) */
    public tr2(s93 s93Var, PreloadCallback preloadCallback) {
        super("com.google.android.gms.ads.internal.client.IAdPreloadCallback");
        this.b = preloadCallback;
    }
}
