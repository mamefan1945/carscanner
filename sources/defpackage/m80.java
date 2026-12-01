package defpackage;

import android.app.Activity;
import android.content.Context;
import android.graphics.Rect;
import android.os.Build;
import androidx.core.view.WindowInsetsCompat;
import androidx.window.extensions.layout.FoldingFeature;
import androidx.window.layout.WindowLayoutInfo;
import androidx.window.layout.WindowMetrics;
import androidx.window.layout.a;
import java.util.ArrayList;
import java.util.List;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class m80 {
    public static final m80 INSTANCE = new m80();

    public static a a(WindowMetrics windowMetrics, FoldingFeature foldingFeature) {
        sh0 sh0Var;
        androidx.window.layout.FoldingFeature.State state;
        windowMetrics.getClass();
        int type = foldingFeature.getType();
        if (type == 1) {
            sh0.Companion.getClass();
            sh0Var = sh0.b;
        } else {
            if (type != 2) {
                return null;
            }
            sh0.Companion.getClass();
            sh0Var = sh0.c;
        }
        int state2 = foldingFeature.getState();
        if (state2 == 1) {
            state = androidx.window.layout.FoldingFeature.State.FLAT;
        } else {
            if (state2 != 2) {
                return null;
            }
            state = androidx.window.layout.FoldingFeature.State.HALF_OPENED;
        }
        Rect bounds = foldingFeature.getBounds();
        bounds.getClass();
        ug ugVar = new ug(bounds);
        Rect bounds2 = windowMetrics.getBounds();
        if (ugVar.a() == 0 && ugVar.b() == 0) {
            return null;
        }
        if (ugVar.b() != bounds2.width() && ugVar.a() != bounds2.height()) {
            return null;
        }
        if (ugVar.b() < bounds2.width() && ugVar.a() < bounds2.height()) {
            return null;
        }
        if (ugVar.b() == bounds2.width() && ugVar.a() == bounds2.height()) {
            return null;
        }
        Rect bounds3 = foldingFeature.getBounds();
        bounds3.getClass();
        return new a(new ug(bounds3), sh0Var, state);
    }

    public static WindowLayoutInfo b(Context context, androidx.window.extensions.layout.WindowLayoutInfo windowLayoutInfo) {
        cy.Companion.getClass();
        int i = Build.VERSION.SDK_INT;
        cy cyVar = i >= 34 ? dy.INSTANCE : ey.INSTANCE;
        cyVar.getClass();
        new ArrayList(new za(new Integer[]{Integer.valueOf(WindowInsetsCompat.Type.statusBars()), Integer.valueOf(WindowInsetsCompat.Type.navigationBars()), Integer.valueOf(WindowInsetsCompat.Type.captionBar()), Integer.valueOf(WindowInsetsCompat.Type.ime()), Integer.valueOf(WindowInsetsCompat.Type.systemGestures()), Integer.valueOf(WindowInsetsCompat.Type.mandatorySystemGestures()), Integer.valueOf(WindowInsetsCompat.Type.tappableElement()), Integer.valueOf(WindowInsetsCompat.Type.displayCutout())}));
        if (i >= 30) {
            cg2.Companion.getClass();
            return c(bg2.a().c(context, cyVar), windowLayoutInfo);
        }
        if (i < 29 || !(context instanceof Activity)) {
            gi0.i("Display Features are only supported after Q. Display features for non-Activity contexts are not expected to be reported on devices running Q.");
            return null;
        }
        cg2.Companion.getClass();
        return c(bg2.a().a((Activity) context, cyVar), windowLayoutInfo);
    }

    public static WindowLayoutInfo c(WindowMetrics windowMetrics, androidx.window.extensions.layout.WindowLayoutInfo windowLayoutInfo) {
        a aVarA;
        windowMetrics.getClass();
        List<FoldingFeature> displayFeatures = windowLayoutInfo.getDisplayFeatures();
        displayFeatures.getClass();
        ArrayList arrayList = new ArrayList();
        for (FoldingFeature foldingFeature : displayFeatures) {
            if (foldingFeature instanceof FoldingFeature) {
                m80 m80Var = INSTANCE;
                foldingFeature.getClass();
                m80Var.getClass();
                aVarA = a(windowMetrics, foldingFeature);
            } else {
                aVarA = null;
            }
            if (aVarA != null) {
                arrayList.add(aVarA);
            }
        }
        return new WindowLayoutInfo(arrayList);
    }
}
