package defpackage;

import android.os.Handler;
import android.webkit.WebView;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class zy2 extends WebView {
    public static final /* synthetic */ int d = 0;
    public final Handler a;
    public final j03 b;
    public boolean c;

    public zy2(mz2 mz2Var, Handler handler, j03 j03Var) {
        super(mz2Var);
        this.c = false;
        this.a = handler;
        this.b = j03Var;
    }

    public final void a(String str, String str2) {
        final String str3 = str + "(" + str2 + ");";
        this.a.post(new Runnable() { // from class: rx2
            @Override // java.lang.Runnable
            public final void run() {
                boolean zBooleanValue;
                zy2 zy2Var = this.zza;
                String str4 = str3;
                synchronized (vo.class) {
                    Boolean bool = vo.a;
                    if (bool == null) {
                        try {
                            zy2Var.evaluateJavascript("(function(){})()", null);
                            bool = Boolean.TRUE;
                            vo.a = bool;
                        } catch (IllegalStateException unused) {
                            bool = Boolean.FALSE;
                            vo.a = bool;
                        }
                        zBooleanValue = bool.booleanValue();
                    } else {
                        zBooleanValue = bool.booleanValue();
                    }
                    throw th;
                }
                if (zBooleanValue) {
                    zy2Var.evaluateJavascript(str4, null);
                } else {
                    zy2Var.loadUrl("javascript:".concat(str4));
                }
            }
        });
    }
}
