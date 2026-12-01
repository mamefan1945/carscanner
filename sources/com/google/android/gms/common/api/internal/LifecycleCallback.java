package com.google.android.gms.common.api.internal;

import android.app.Activity;
import android.content.ContextWrapper;
import android.content.Intent;
import android.os.Bundle;
import androidx.fragment.app.FragmentActivity;
import androidx.fragment.app.FragmentManager;
import defpackage.e03;
import defpackage.e43;
import defpackage.hl2;
import defpackage.jj1;
import defpackage.v20;
import java.io.FileDescriptor;
import java.io.PrintWriter;
import java.lang.ref.WeakReference;
import java.util.WeakHashMap;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public class LifecycleCallback {
    protected final LifecycleFragment mLifecycleFragment;

    public LifecycleCallback(LifecycleFragment lifecycleFragment) {
        this.mLifecycleFragment = lifecycleFragment;
    }

    public static LifecycleFragment getFragment(LifecycleActivity lifecycleActivity) {
        hl2 hl2Var;
        e43 e43Var;
        Activity activity = lifecycleActivity.a;
        if (activity instanceof FragmentActivity) {
            FragmentActivity fragmentActivity = (FragmentActivity) activity;
            WeakHashMap weakHashMap = e43.b;
            FragmentManager supportFragmentManager = fragmentActivity.getSupportFragmentManager();
            WeakHashMap weakHashMap2 = e43.b;
            WeakReference weakReference = (WeakReference) weakHashMap2.get(fragmentActivity);
            if (weakReference != null && (e43Var = (e43) weakReference.get()) != null) {
                return e43Var;
            }
            try {
                e43 e43Var2 = (e43) supportFragmentManager.findFragmentByTag("SLifecycleFragmentImpl");
                if (e43Var2 == null || e43Var2.isRemoving()) {
                    e43Var2 = new e43();
                    supportFragmentManager.beginTransaction().add(e43Var2, "SLifecycleFragmentImpl").commitAllowingStateLoss();
                }
                weakHashMap2.put(fragmentActivity, new WeakReference(e43Var2));
                return e43Var2;
            } catch (ClassCastException e) {
                v20.j("Fragment with tag SLifecycleFragmentImpl is not a SupportLifecycleFragmentImpl", e);
                return null;
            }
        }
        if (activity == null) {
            jj1.h("Can't get fragment for unexpected activity.");
            return null;
        }
        WeakHashMap weakHashMap3 = hl2.b;
        WeakReference weakReference2 = (WeakReference) weakHashMap3.get(activity);
        if (weakReference2 != null && (hl2Var = (hl2) weakReference2.get()) != null) {
            return hl2Var;
        }
        try {
            hl2 hl2Var2 = (hl2) activity.getFragmentManager().findFragmentByTag("LifecycleFragmentImpl");
            if (hl2Var2 == null || hl2Var2.isRemoving()) {
                hl2Var2 = new hl2();
                activity.getFragmentManager().beginTransaction().add(hl2Var2, "LifecycleFragmentImpl").commitAllowingStateLoss();
            }
            weakHashMap3.put(activity, new WeakReference(hl2Var2));
            return hl2Var2;
        } catch (ClassCastException e2) {
            v20.j("Fragment with tag LifecycleFragmentImpl is not a LifecycleFragmentImpl", e2);
            return null;
        }
    }

    public Activity getActivity() {
        Activity lifecycleActivity = this.mLifecycleFragment.getLifecycleActivity();
        e03.g(lifecycleActivity);
        return lifecycleActivity;
    }

    public void onDestroy() {
    }

    public void onResume() {
    }

    public void onStart() {
    }

    public void onStop() {
    }

    public void onCreate(Bundle bundle) {
    }

    public void onSaveInstanceState(Bundle bundle) {
    }

    public void onActivityResult(int i, int i2, Intent intent) {
    }

    public static LifecycleFragment getFragment(Activity activity) {
        return getFragment(new LifecycleActivity(activity));
    }

    public static LifecycleFragment getFragment(ContextWrapper contextWrapper) {
        throw new UnsupportedOperationException();
    }

    public void dump(String str, FileDescriptor fileDescriptor, PrintWriter printWriter, String[] strArr) {
    }
}
