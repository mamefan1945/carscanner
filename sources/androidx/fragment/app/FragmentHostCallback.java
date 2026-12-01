package androidx.fragment.app;

import android.app.Activity;
import android.content.Context;
import android.content.Intent;
import android.content.IntentSender;
import android.os.Bundle;
import android.os.Handler;
import android.view.LayoutInflater;
import android.view.View;
import androidx.core.app.ActivityCompat;
import androidx.core.content.ContextCompat;
import defpackage.cd0;
import defpackage.my1;
import java.io.FileDescriptor;
import java.io.PrintWriter;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public abstract class FragmentHostCallback<H> extends FragmentContainer {
    public final Activity a;
    public final Context b;
    public final Handler c;
    public final int d;
    public final cd0 e;

    public FragmentHostCallback(Activity activity, Context context, Handler handler, int i) {
        context.getClass();
        handler.getClass();
        this.a = activity;
        this.b = context;
        this.c = handler;
        this.d = i;
        this.e = new cd0();
    }

    public final Activity getActivity() {
        return this.a;
    }

    public final Context getContext() {
        return this.b;
    }

    public final FragmentManager getFragmentManager() {
        return this.e;
    }

    public final Handler getHandler() {
        return this.c;
    }

    public void onDump(String str, FileDescriptor fileDescriptor, PrintWriter printWriter, String[] strArr) {
        str.getClass();
        printWriter.getClass();
    }

    @Override // androidx.fragment.app.FragmentContainer
    public View onFindViewById(int i) {
        return null;
    }

    public abstract H onGetHost();

    public LayoutInflater onGetLayoutInflater() {
        LayoutInflater layoutInflaterFrom = LayoutInflater.from(this.b);
        layoutInflaterFrom.getClass();
        return layoutInflaterFrom;
    }

    public int onGetWindowAnimations() {
        return this.d;
    }

    @Override // androidx.fragment.app.FragmentContainer
    public boolean onHasView() {
        return true;
    }

    public boolean onHasWindowAnimations() {
        return true;
    }

    public void onRequestPermissionsFromFragment(Fragment fragment, String[] strArr, int i) {
        fragment.getClass();
        strArr.getClass();
    }

    public boolean onShouldSaveFragmentState(Fragment fragment) {
        fragment.getClass();
        return true;
    }

    public boolean onShouldShowRequestPermissionRationale(String str) {
        str.getClass();
        return false;
    }

    public void onStartActivityFromFragment(Fragment fragment, Intent intent, int i, Bundle bundle) {
        fragment.getClass();
        intent.getClass();
        if (i == -1) {
            ContextCompat.startActivity(this.b, intent, bundle);
        } else {
            my1.k("Starting activity with a requestCode requires a FragmentActivity host");
        }
    }

    public void onStartIntentSenderFromFragment(Fragment fragment, IntentSender intentSender, int i, Intent intent, int i2, int i3, int i4, Bundle bundle) {
        fragment.getClass();
        intentSender.getClass();
        if (i != -1) {
            my1.k("Starting intent sender with a requestCode requires a FragmentActivity host");
            return;
        }
        Activity activity = this.a;
        if (activity != null) {
            ActivityCompat.startIntentSenderForResult(activity, intentSender, i, intent, i2, i3, i4, bundle);
        } else {
            my1.k("Starting intent sender with a requestCode requires a FragmentActivity host");
        }
    }

    public void onSupportInvalidateOptionsMenu() {
    }

    public void onStartActivityFromFragment(Fragment fragment, Intent intent, int i) {
        fragment.getClass();
        intent.getClass();
        onStartActivityFromFragment(fragment, intent, i, null);
    }

    /* JADX WARN: 'this' call moved to the top of the method (can break code semantics) */
    public FragmentHostCallback(Context context, Handler handler, int i) {
        this(context instanceof Activity ? (Activity) context : null, context, handler, i);
        context.getClass();
        handler.getClass();
    }

    /* JADX WARN: 'this' call moved to the top of the method (can break code semantics) */
    public FragmentHostCallback(FragmentActivity fragmentActivity) {
        this(fragmentActivity, fragmentActivity, new Handler(), 0);
        fragmentActivity.getClass();
    }
}
