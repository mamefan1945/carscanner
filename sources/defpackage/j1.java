package defpackage;

import android.content.Context;
import androidx.appcompat.app.ActionBar;
import androidx.appcompat.app.ActionBarDrawerToggle;
import androidx.appcompat.app.AppCompatActivity;
import androidx.appcompat.graphics.drawable.DrawerArrowDrawable;
import androidx.navigation.ui.AppBarConfiguration;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class j1 extends h {
    public final AppCompatActivity f;

    /* JADX WARN: Illegal instructions before constructor call */
    public j1(AppCompatActivity appCompatActivity, AppBarConfiguration appBarConfiguration) {
        ActionBarDrawerToggle.Delegate drawerToggleDelegate = appCompatActivity.getDrawerToggleDelegate();
        if (drawerToggleDelegate == null) {
            t31.f(appCompatActivity, "Activity ", " does not have a DrawerToggleDelegate set");
            throw null;
        }
        Context actionBarThemedContext = drawerToggleDelegate.getActionBarThemedContext();
        actionBarThemedContext.getClass();
        super(actionBarThemedContext, appBarConfiguration);
        this.f = appCompatActivity;
    }

    @Override // defpackage.h
    public final void a(DrawerArrowDrawable drawerArrowDrawable, int i) {
        AppCompatActivity appCompatActivity = this.f;
        ActionBar supportActionBar = appCompatActivity.getSupportActionBar();
        if (supportActionBar == null) {
            t31.f(appCompatActivity, "Activity ", " does not have an ActionBar set via setSupportActionBar()");
            return;
        }
        supportActionBar.setDisplayHomeAsUpEnabled(drawerArrowDrawable != null);
        ActionBarDrawerToggle.Delegate drawerToggleDelegate = appCompatActivity.getDrawerToggleDelegate();
        if (drawerToggleDelegate != null) {
            drawerToggleDelegate.setActionBarUpIndicator(drawerArrowDrawable, i);
        } else {
            t31.f(appCompatActivity, "Activity ", " does not have a DrawerToggleDelegate set");
        }
    }

    @Override // defpackage.h
    public final void b(CharSequence charSequence) {
        AppCompatActivity appCompatActivity = this.f;
        ActionBar supportActionBar = appCompatActivity.getSupportActionBar();
        if (supportActionBar != null) {
            supportActionBar.setTitle(charSequence);
        } else {
            t31.f(appCompatActivity, "Activity ", " does not have an ActionBar set via setSupportActionBar()");
        }
    }
}
