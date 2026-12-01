package defpackage;

import android.app.Activity;
import androidx.window.embedding.EmbeddedActivityWindowInfo;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class t3 {
    public final Activity a;
    public final r2 b;
    public EmbeddedActivityWindowInfo c;

    public t3(u3 u3Var, Activity activity, r2 r2Var) {
        this.a = activity;
        this.b = r2Var;
    }

    public final void a(androidx.window.extensions.embedding.EmbeddedActivityWindowInfo embeddedActivityWindowInfo) {
        boolean zIsEmbedded;
        Activity activity = embeddedActivityWindowInfo.getActivity();
        activity.getClass();
        if (this.a.equals(activity)) {
            EmbeddedActivityWindowInfo embeddedActivityWindowInfoC = u3.c(embeddedActivityWindowInfo);
            EmbeddedActivityWindowInfo embeddedActivityWindowInfo2 = this.c;
            if (embeddedActivityWindowInfo2 != null) {
                zIsEmbedded = true;
                if (embeddedActivityWindowInfo2.isEmbedded() == embeddedActivityWindowInfoC.isEmbedded()) {
                    zIsEmbedded = !embeddedActivityWindowInfoC.isEmbedded() ? false : true ^ embeddedActivityWindowInfo2.equals(embeddedActivityWindowInfoC);
                }
            } else {
                zIsEmbedded = embeddedActivityWindowInfoC.isEmbedded();
            }
            if (zIsEmbedded) {
                this.c = embeddedActivityWindowInfoC;
                this.b.accept(embeddedActivityWindowInfoC);
            }
        }
    }
}
