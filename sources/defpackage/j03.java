package defpackage;

import android.app.Application;
import android.app.Dialog;
import android.content.ActivityNotFoundException;
import android.content.Intent;
import android.net.Uri;
import android.os.Handler;
import android.text.TextUtils;
import android.util.Log;
import androidx.core.app.NotificationCompat;
import com.google.android.ump.ConsentForm;
import java.util.Queue;
import java.util.concurrent.Executor;
import org.json.JSONObject;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class j03 implements h43 {
    public final Application a;
    public final mz2 b;
    public final Handler c;
    public final Executor d;
    public final l73 e;
    public final vn f;
    public final ct2 g;
    public final hp2 h;

    public j03(Application application, mz2 mz2Var, Handler handler, Executor executor, l73 l73Var, vn vnVar, ct2 ct2Var, hp2 hp2Var) {
        this.a = application;
        this.b = mz2Var;
        this.c = handler;
        this.d = executor;
        this.e = l73Var;
        this.f = vnVar;
        this.g = ct2Var;
        this.h = hp2Var;
    }

    @Override // defpackage.h43
    public final Executor a() {
        final Handler handler = this.c;
        return new Executor() { // from class: f03
            @Override // java.util.concurrent.Executor
            public final void execute(Runnable runnable) {
                handler.post(runnable);
            }
        };
    }

    /* JADX WARN: Can't fix incorrect switch cases order, some code will duplicate */
    /* JADX WARN: Code duplicated, block: B:27:0x005a  */
    /* JADX WARN: Code duplicated, block: B:30:0x005f  */
    /* JADX WARN: Code duplicated, block: B:33:0x0072  */
    /* JADX WARN: Code duplicated, block: B:37:0x0085  */
    /* JADX WARN: Code duplicated, block: B:39:0x009a  */
    /* JADX WARN: Code duplicated, block: B:41:0x00a5  */
    /* JADX WARN: Code duplicated, block: B:44:0x00b8  */
    /* JADX WARN: Code duplicated, block: B:48:0x00cb  */
    @Override // defpackage.h43
    public final boolean b(String str, JSONObject jSONObject) {
        int i;
        Dialog dialog;
        fs2 fs2Var;
        ConsentForm.OnConsentFormDismissedListener onConsentFormDismissedListener;
        ct2 ct2Var = this.g;
        switch (str) {
            case "load_complete":
                ps2 ps2Var = (ps2) ct2Var.j.getAndSet(null);
                if (ps2Var != null) {
                    if (!ct2Var.m && !ct2Var.n) {
                        v23 v23Var = ct2Var.f;
                        v23Var.a((Queue) v23Var.zzb.get(), 4, 5, null);
                    }
                    ps2Var.onConsentFormLoadSuccess(ct2Var);
                    return true;
                }
            case "configure_app_assets":
                this.d.execute(new i03(this));
                return true;
            case "browser":
                String strOptString = jSONObject.optString("url");
                if (TextUtils.isEmpty(strOptString)) {
                    Log.d("UserMessagingPlatform", "Action[browser]: empty url.");
                }
                Uri uri = Uri.parse(strOptString);
                if (uri.getScheme() == null) {
                    Log.d("UserMessagingPlatform", "Action[browser]: empty scheme: ".concat(String.valueOf(strOptString)));
                }
                try {
                    this.b.startActivity(new Intent("android.intent.action.VIEW", uri));
                    return true;
                } catch (ActivityNotFoundException e) {
                    Log.d("UserMessagingPlatform", "Action[browser]: can not open url: ".concat(String.valueOf(strOptString)), e);
                    return true;
                }
            case "dismiss":
                switch (jSONObject.optString(NotificationCompat.CATEGORY_STATUS)) {
                    case "CONSENT_SIGNAL_NON_PERSONALIZED_ADS":
                    case "personalized":
                    case "CONSENT_SIGNAL_SUFFICIENT":
                    case "CONSENT_SIGNAL_PERSONALIZED_ADS":
                    case "non_personalized":
                        i = 3;
                        dialog = ct2Var.g;
                        if (dialog != null) {
                            dialog.dismiss();
                            ct2Var.g = null;
                        }
                        ct2Var.b.a = null;
                        fs2Var = (fs2) ct2Var.l.getAndSet(null);
                        if (fs2Var != null) {
                            fs2Var.b.a.unregisterActivityLifecycleCallbacks(fs2Var);
                        }
                        onConsentFormDismissedListener = (ConsentForm.OnConsentFormDismissedListener) ct2Var.k.getAndSet(null);
                        if (onConsentFormDismissedListener != null) {
                            ct2Var.c.b.edit().putInt("consent_status", i).commit();
                            onConsentFormDismissedListener.onConsentFormDismissed(null);
                            return true;
                        }
                    case "CONSENT_SIGNAL_NOT_REQUIRED":
                        i = 1;
                        dialog = ct2Var.g;
                        if (dialog != null) {
                            dialog.dismiss();
                            ct2Var.g = null;
                        }
                        ct2Var.b.a = null;
                        fs2Var = (fs2) ct2Var.l.getAndSet(null);
                        if (fs2Var != null) {
                            fs2Var.b.a.unregisterActivityLifecycleCallbacks(fs2Var);
                        }
                        onConsentFormDismissedListener = (ConsentForm.OnConsentFormDismissedListener) ct2Var.k.getAndSet(null);
                        if (onConsentFormDismissedListener != null) {
                            ct2Var.c.b.edit().putInt("consent_status", i).commit();
                            onConsentFormDismissedListener.onConsentFormDismissed(null);
                            return true;
                        }
                    default:
                        xb3 xb3Var = new xb3(1, "We are getting something wrong with the webview.");
                        Dialog dialog2 = ct2Var.g;
                        if (dialog2 != null) {
                            dialog2.dismiss();
                            ct2Var.g = null;
                        }
                        ct2Var.b.a = null;
                        fs2 fs2Var2 = (fs2) ct2Var.l.getAndSet(null);
                        if (fs2Var2 != null) {
                            fs2Var2.b.a.unregisterActivityLifecycleCallbacks(fs2Var2);
                        }
                        ConsentForm.OnConsentFormDismissedListener onConsentFormDismissedListener2 = (ConsentForm.OnConsentFormDismissedListener) ct2Var.k.getAndSet(null);
                        if (onConsentFormDismissedListener2 != null) {
                            ct2Var.c(xb3Var);
                            onConsentFormDismissedListener2.onConsentFormDismissed(xb3Var.a());
                            return true;
                        }
                }
            default:
                return false;
        }
    }

    public final void c(String str) {
        Log.d("UserMessagingPlatform", "Receive consent action: ".concat(String.valueOf(str)));
        Uri uri = Uri.parse(str);
        String queryParameter = uri.getQueryParameter("action");
        String queryParameter2 = uri.getQueryParameter("args");
        h43[] h43VarArr = {this, this.f};
        l73 l73Var = this.e;
        l73Var.getClass();
        l73Var.a.execute(new zz2(queryParameter, queryParameter2, h43VarArr));
    }
}
