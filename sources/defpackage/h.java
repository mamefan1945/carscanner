package defpackage;

import android.animation.ObjectAnimator;
import android.content.Context;
import android.os.Bundle;
import androidx.appcompat.graphics.drawable.DrawerArrowDrawable;
import androidx.customview.widget.Openable;
import androidx.navigation.NavController;
import androidx.navigation.NavDestination;
import androidx.navigation.ui.AppBarConfiguration;
import java.lang.ref.WeakReference;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public abstract class h implements NavController.OnDestinationChangedListener {
    public final Context a;
    public final AppBarConfiguration b;
    public final WeakReference c;
    public DrawerArrowDrawable d;
    public ObjectAnimator e;

    public h(Context context, AppBarConfiguration appBarConfiguration) {
        this.a = context;
        this.b = appBarConfiguration;
        Openable openableLayout = appBarConfiguration.getOpenableLayout();
        this.c = openableLayout != null ? new WeakReference(openableLayout) : null;
    }

    public abstract void a(DrawerArrowDrawable drawerArrowDrawable, int i);

    public abstract void b(CharSequence charSequence);

    @Override // androidx.navigation.NavController.OnDestinationChangedListener
    public void onDestinationChanged(NavController navController, NavDestination navDestination, Bundle bundle) {
        z91 z91Var;
        navController.getClass();
        navDestination.getClass();
        if (navDestination instanceof wy) {
            return;
        }
        WeakReference weakReference = this.c;
        Openable openable = weakReference != null ? (Openable) weakReference.get() : null;
        if (weakReference != null && openable == null) {
            navController.removeOnDestinationChangedListener(this);
            return;
        }
        Context context = this.a;
        String strFillInLabel = navDestination.fillInLabel(context, bundle);
        if (strFillInLabel != null) {
            b(strFillInLabel);
        }
        boolean zIsTopLevelDestination = this.b.isTopLevelDestination(navDestination);
        if (openable == null && zIsTopLevelDestination) {
            a(null, 0);
            return;
        }
        boolean z = openable != null && zIsTopLevelDestination;
        DrawerArrowDrawable drawerArrowDrawable = this.d;
        if (drawerArrowDrawable != null) {
            z91Var = new z91(drawerArrowDrawable, Boolean.TRUE);
        } else {
            DrawerArrowDrawable drawerArrowDrawable2 = new DrawerArrowDrawable(context);
            this.d = drawerArrowDrawable2;
            z91Var = new z91(drawerArrowDrawable2, Boolean.FALSE);
        }
        DrawerArrowDrawable drawerArrowDrawable3 = (DrawerArrowDrawable) z91Var.a;
        boolean zBooleanValue = ((Boolean) z91Var.b).booleanValue();
        a(drawerArrowDrawable3, z ? mh1.nav_app_bar_open_drawer_description : mh1.nav_app_bar_navigate_up_description);
        float f = z ? qf.HUE_RED : 1.0f;
        if (!zBooleanValue) {
            drawerArrowDrawable3.setProgress(f);
            return;
        }
        float progress = drawerArrowDrawable3.getProgress();
        ObjectAnimator objectAnimator = this.e;
        if (objectAnimator != null) {
            objectAnimator.cancel();
        }
        ObjectAnimator objectAnimatorOfFloat = ObjectAnimator.ofFloat(drawerArrowDrawable3, "progress", progress, f);
        this.e = objectAnimatorOfFloat;
        objectAnimatorOfFloat.getClass();
        objectAnimatorOfFloat.start();
    }
}
