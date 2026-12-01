package com.google.android.gms.common;

import android.R;
import android.app.Activity;
import android.app.AlertDialog;
import android.app.Dialog;
import android.app.Notification;
import android.app.NotificationChannel;
import android.app.NotificationManager;
import android.app.PendingIntent;
import android.content.Context;
import android.content.DialogInterface;
import android.content.Intent;
import android.content.IntentFilter;
import android.content.pm.PackageManager;
import android.content.res.Resources;
import android.util.Log;
import android.util.TypedValue;
import android.widget.ProgressBar;
import androidx.activity.result.ActivityResultLauncher;
import androidx.core.app.NotificationCompat;
import androidx.core.app.i;
import androidx.core.content.ContextCompat;
import androidx.fragment.app.Fragment;
import androidx.fragment.app.FragmentActivity;
import androidx.fragment.app.FragmentManager;
import com.google.android.gms.common.api.GoogleApi;
import com.google.android.gms.common.api.GoogleApiActivity;
import com.google.android.gms.common.api.HasApiKey;
import com.google.android.gms.common.api.internal.GoogleApiManager;
import com.google.android.gms.common.api.internal.LifecycleCallback;
import com.google.android.gms.common.api.internal.LifecycleFragment;
import com.google.android.gms.common.api.internal.TaskApiCall;
import com.google.android.gms.common.api.internal.zabr;
import com.google.android.gms.common.api.internal.zabs;
import com.google.android.gms.tasks.Task;
import com.google.android.gms.tasks.TaskCompletionSource;
import defpackage.ah0;
import defpackage.al2;
import defpackage.b2;
import defpackage.d72;
import defpackage.e03;
import defpackage.eg1;
import defpackage.ej2;
import defpackage.ek2;
import defpackage.gk2;
import defpackage.gm0;
import defpackage.hj2;
import defpackage.k11;
import defpackage.k60;
import defpackage.kk2;
import defpackage.lk2;
import defpackage.nz1;
import defpackage.o7;
import defpackage.oh1;
import defpackage.pl0;
import defpackage.qc;
import defpackage.qj2;
import defpackage.qk2;
import defpackage.rc;
import defpackage.rm3;
import defpackage.sk2;
import defpackage.uk2;
import defpackage.uy1;
import java.util.ArrayList;
import java.util.Arrays;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public class GoogleApiAvailability extends GoogleApiAvailabilityLight {
    public static final String GOOGLE_PLAY_SERVICES_PACKAGE = "com.google.android.gms";
    public String b;
    public al2 c;
    public static final Object d = new Object();
    public static final GoogleApiAvailability e = new GoogleApiAvailability();
    public static final int GOOGLE_PLAY_SERVICES_VERSION_CODE = GoogleApiAvailabilityLight.GOOGLE_PLAY_SERVICES_VERSION_CODE;

    public static AlertDialog a(Context context, int i, sk2 sk2Var, DialogInterface.OnCancelListener onCancelListener, ej2 ej2Var) {
        if (i == 0) {
            return null;
        }
        TypedValue typedValue = new TypedValue();
        context.getTheme().resolveAttribute(R.attr.alertDialogTheme, typedValue, true);
        AlertDialog.Builder builder = "Theme.Dialog.Alert".equals(context.getResources().getResourceEntryName(typedValue.resourceId)) ? new AlertDialog.Builder(context, 5) : null;
        if (builder == null) {
            builder = new AlertDialog.Builder(context);
        }
        builder.setMessage(kk2.b(context, i));
        if (onCancelListener != null) {
            builder.setOnCancelListener(onCancelListener);
        }
        String strC = kk2.c(context, i);
        DialogInterface.OnClickListener onClickListener = sk2Var;
        if (strC != null) {
            if (sk2Var == null) {
                onClickListener = ej2Var;
            }
            builder.setPositiveButton(strC, onClickListener);
        }
        String strA = kk2.a(context, i);
        if (strA != null) {
            builder.setTitle(strA);
        }
        Log.w("GoogleApiAvailability", b2.j(i, "Creating dialog for Google Play services availability issue. ConnectionResult="), new IllegalArgumentException());
        return builder.create();
    }

    public static void c(Activity activity, Dialog dialog, String str, DialogInterface.OnCancelListener onCancelListener) {
        try {
            if (activity instanceof FragmentActivity) {
                FragmentManager supportFragmentManager = ((FragmentActivity) activity).getSupportFragmentManager();
                nz1 nz1Var = new nz1();
                e03.h(dialog, "Cannot display null dialog");
                dialog.setOnCancelListener(null);
                dialog.setOnDismissListener(null);
                nz1Var.a = dialog;
                if (onCancelListener != null) {
                    nz1Var.b = onCancelListener;
                }
                nz1Var.show(supportFragmentManager, str);
                return;
            }
        } catch (NoClassDefFoundError unused) {
        }
        android.app.FragmentManager fragmentManager = activity.getFragmentManager();
        k60 k60Var = new k60();
        e03.h(dialog, "Cannot display null dialog");
        dialog.setOnCancelListener(null);
        dialog.setOnDismissListener(null);
        k60Var.a = dialog;
        if (onCancelListener != null) {
            k60Var.b = onCancelListener;
        }
        k60Var.show(fragmentManager, str);
    }

    public static GoogleApiAvailability getInstance() {
        return e;
    }

    public static final Task zaj(HasApiKey hasApiKey, HasApiKey... hasApiKeyArr) {
        e03.h(hasApiKey, "Requested API must not be null.");
        for (HasApiKey hasApiKey2 : hasApiKeyArr) {
            e03.h(hasApiKey2, "Requested API must not be null.");
        }
        ArrayList arrayList = new ArrayList(hasApiKeyArr.length + 1);
        arrayList.add(hasApiKey);
        arrayList.addAll(Arrays.asList(hasApiKeyArr));
        return GoogleApiManager.zab().zah(arrayList);
    }

    public final void b(Context context, int i, PendingIntent pendingIntent) {
        int i2;
        String str;
        Log.w("GoogleApiAvailability", b2.k(i, "GMS core API Availability. ConnectionResult=", ", tag=null"), new IllegalArgumentException());
        if (i == 18) {
            new gk2(this, context).sendEmptyMessageDelayed(1, 120000L);
            return;
        }
        if (pendingIntent == null) {
            if (i == 6) {
                Log.w("GoogleApiAvailability", "Missing resolution for ConnectionResult.RESOLUTION_REQUIRED. Call GoogleApiAvailability#showErrorNotification(Context, ConnectionResult) instead.");
                return;
            }
            return;
        }
        String strF = i == 6 ? kk2.f(context, "common_google_play_services_resolution_required_title") : kk2.a(context, i);
        if (strF == null) {
            strF = context.getResources().getString(oh1.common_google_play_services_notification_ticker);
        }
        String strE = (i == 6 || i == 19) ? kk2.e(context, "common_google_play_services_resolution_required_text", kk2.d(context)) : kk2.b(context, i);
        Resources resources = context.getResources();
        Object systemService = context.getSystemService("notification");
        e03.g(systemService);
        NotificationManager notificationManager = (NotificationManager) systemService;
        NotificationCompat.Builder contentTitle = new NotificationCompat.Builder(context).setLocalOnly(true).setAutoCancel(true).setContentTitle(strF);
        i iVar = new i();
        iVar.d = NotificationCompat.Builder.limitCharSequenceLength(strE);
        NotificationCompat.Builder style = contentTitle.setStyle(iVar);
        PackageManager packageManager = context.getPackageManager();
        Boolean boolValueOf = d72.d;
        if (boolValueOf == null) {
            boolValueOf = Boolean.valueOf(packageManager.hasSystemFeature("android.hardware.type.watch"));
            d72.d = boolValueOf;
        }
        boolean zBooleanValue = boolValueOf.booleanValue();
        int i3 = R.drawable.stat_sys_warning;
        if (zBooleanValue) {
            int i4 = context.getApplicationInfo().icon;
            if (i4 != 0) {
                i3 = i4;
            }
            style.setSmallIcon(i3).setPriority(2);
            if (d72.q(context)) {
                style.addAction(eg1.common_full_open_on_phone, resources.getString(oh1.common_open_on_phone), pendingIntent);
            } else {
                style.setContentIntent(pendingIntent);
            }
        } else {
            style.setSmallIcon(R.drawable.stat_sys_warning).setTicker(resources.getString(oh1.common_google_play_services_notification_ticker)).setWhen(System.currentTimeMillis()).setContentIntent(pendingIntent).setContentText(strE);
        }
        if (uy1.e()) {
            if (!uy1.e()) {
                throw new IllegalStateException();
            }
            synchronized (d) {
                str = this.b;
            }
            if (str == null) {
                str = "com.google.android.gms.availability";
                NotificationChannel notificationChannel = notificationManager.getNotificationChannel("com.google.android.gms.availability");
                String string = context.getResources().getString(oh1.common_google_play_services_notification_channel_name);
                if (notificationChannel == null) {
                    notificationManager.createNotificationChannel(new NotificationChannel("com.google.android.gms.availability", string, 4));
                } else if (!string.contentEquals(notificationChannel.getName())) {
                    notificationChannel.setName(string);
                    notificationManager.createNotificationChannel(notificationChannel);
                }
            }
            style.setChannelId(str);
        }
        Notification notificationBuild = style.build();
        if (i == 1 || i == 2 || i == 3) {
            ah0.a.set(false);
            i2 = 10436;
        } else {
            i2 = 39789;
        }
        notificationManager.notify(i2, notificationBuild);
    }

    public Task<Void> checkApiAvailability(GoogleApi<?> googleApi, GoogleApi<?>... googleApiArr) {
        return zaj(googleApi, googleApiArr).onSuccessTask(qc.b);
    }

    public Dialog getErrorDialog(Fragment fragment, int i, int i2, DialogInterface.OnCancelListener onCancelListener) {
        return a(fragment.requireContext(), i, new lk2(super.getErrorResolutionIntent(fragment.requireContext(), i, "d"), fragment, i2, (byte) 1), onCancelListener, null);
    }

    public PendingIntent getErrorResolutionPendingIntent(Context context, ConnectionResult connectionResult) {
        return connectionResult.hasResolution() ? connectionResult.getResolution() : getErrorResolutionPendingIntent(context, connectionResult.getErrorCode(), 0);
    }

    @Override // com.google.android.gms.common.GoogleApiAvailabilityLight
    public final String getErrorString(int i) {
        return super.getErrorString(i);
    }

    @Override // com.google.android.gms.common.GoogleApiAvailabilityLight
    public final boolean isUserResolvableError(int i) {
        return super.isUserResolvableError(i);
    }

    public Task<Void> makeGooglePlayServicesAvailable(Activity activity) {
        int i = GOOGLE_PLAY_SERVICES_VERSION_CODE;
        e03.e("makeGooglePlayServicesAvailable must be called from the main thread");
        int iIsGooglePlayServicesAvailable = super.isGooglePlayServicesAvailable(activity, i);
        if (iIsGooglePlayServicesAvailable == 0) {
            rm3 rm3Var = new rm3();
            rm3Var.a(null);
            return rm3Var;
        }
        LifecycleFragment fragment = LifecycleCallback.getFragment(activity);
        qj2 qj2Var = (qj2) fragment.getCallbackOrNull("GmsAvailabilityHelper", qj2.class);
        if (qj2Var == null) {
            qj2Var = new qj2(fragment);
        } else if (qj2Var.b.getTask().isComplete()) {
            qj2Var.b = new TaskCompletionSource();
        }
        qj2Var.zaf(new ConnectionResult(iIsGooglePlayServicesAvailable, null), 0);
        return qj2Var.b.getTask();
    }

    public void setDefaultNotificationChannelId(Context context, String str) {
        if (uy1.e()) {
            Object systemService = context.getSystemService("notification");
            e03.g(systemService);
            e03.g(((NotificationManager) systemService).getNotificationChannel(str));
        }
        synchronized (d) {
            this.b = str;
        }
    }

    public boolean showErrorDialogFragment(Activity activity, int i, ActivityResultLauncher<gm0> activityResultLauncher, DialogInterface.OnCancelListener onCancelListener) {
        AlertDialog alertDialogA = a(activity, i, null, onCancelListener, new ej2(this, activity, i, activityResultLauncher));
        if (alertDialogA == null) {
            return false;
        }
        c(activity, alertDialogA, "GooglePlayServicesErrorDialog", onCancelListener);
        return true;
    }

    public void showErrorNotification(Context context, ConnectionResult connectionResult) {
        b(context, connectionResult.getErrorCode(), getErrorResolutionPendingIntent(context, connectionResult));
        zae(context, connectionResult, false);
    }

    public final boolean zab(Activity activity, LifecycleFragment lifecycleFragment, int i, int i2, DialogInterface.OnCancelListener onCancelListener) {
        AlertDialog alertDialogA = a(activity, i, new qk2(super.getErrorResolutionIntent(activity, i, "d"), lifecycleFragment), onCancelListener, null);
        if (alertDialogA == null) {
            return false;
        }
        c(activity, alertDialogA, "GooglePlayServicesErrorDialog", onCancelListener);
        return true;
    }

    public final boolean zad(Context context, ConnectionResult connectionResult, int i) {
        PendingIntent errorResolutionPendingIntent;
        if (pl0.x(context) || (errorResolutionPendingIntent = getErrorResolutionPendingIntent(context, connectionResult)) == null) {
            return false;
        }
        int errorCode = connectionResult.getErrorCode();
        int i2 = GoogleApiActivity.a;
        Intent intent = new Intent(context, (Class<?>) GoogleApiActivity.class);
        intent.putExtra("pending_intent", errorResolutionPendingIntent);
        intent.putExtra("failing_client_id", i);
        intent.putExtra("notify_manager", true);
        b(context, errorCode, PendingIntent.getActivity(context, 0, intent, uk2.zaa | 134217728));
        zae(context, connectionResult, false);
        return true;
    }

    public final void zae(Context context, ConnectionResult connectionResult, boolean z) {
        Integer clientMethodKey = connectionResult.getClientMethodKey();
        hj2 hj2Var = new hj2(clientMethodKey == null ? -1 : clientMethodKey.intValue(), context.getPackageName(), System.currentTimeMillis(), connectionResult.getErrorCode(), z);
        al2 al2Var = this.c;
        if (al2Var == null) {
            al2Var = new al2(context, al2.k, o7.NO_OPTIONS, GoogleApi.Settings.DEFAULT_SETTINGS);
            this.c = al2Var;
        }
        TaskApiCall.Builder builder = TaskApiCall.builder();
        builder.setFeatures(ek2.zab);
        builder.setAutoResolveMissingFeatures(false);
        builder.run(new k11(hj2Var, (byte) 21));
        al2Var.doBestEffortWrite(builder.build());
    }

    public final Dialog zaf(Activity activity, DialogInterface.OnCancelListener onCancelListener) {
        ProgressBar progressBar = new ProgressBar(activity, null, R.attr.progressBarStyleLarge);
        progressBar.setIndeterminate(true);
        progressBar.setVisibility(0);
        AlertDialog.Builder builder = new AlertDialog.Builder(activity);
        builder.setView(progressBar);
        builder.setMessage(kk2.b(activity, 18));
        builder.setPositiveButton("", (DialogInterface.OnClickListener) null);
        AlertDialog alertDialogCreate = builder.create();
        c(activity, alertDialogCreate, "GooglePlayServicesUpdatingDialog", onCancelListener);
        return alertDialogCreate;
    }

    public final zabs zag(Context context, zabr zabrVar) {
        IntentFilter intentFilter = new IntentFilter("android.intent.action.PACKAGE_ADDED");
        intentFilter.addDataScheme("package");
        zabs zabsVar = new zabs(zabrVar);
        ContextCompat.registerReceiver(context, zabsVar, intentFilter, 2);
        zabsVar.zaa(context);
        if (isUninstalledAppPossiblyUpdating(context, "com.google.android.gms")) {
            return zabsVar;
        }
        zabrVar.zaa();
        zabsVar.zab();
        return null;
    }

    public Task<Void> checkApiAvailability(HasApiKey<?> hasApiKey, HasApiKey<?>... hasApiKeyArr) {
        return zaj(hasApiKey, hasApiKeyArr).onSuccessTask(rc.b);
    }

    public void showErrorNotification(Context context, int i) {
        b(context, i, getErrorResolutionPendingIntent(context, i, 0, "n"));
    }

    @Override // com.google.android.gms.common.GoogleApiAvailabilityLight
    public PendingIntent getErrorResolutionPendingIntent(Context context, int i, int i2) {
        return super.getErrorResolutionPendingIntent(context, i, i2);
    }

    public boolean showErrorDialogFragment(Activity activity, int i, int i2, DialogInterface.OnCancelListener onCancelListener) {
        Dialog errorDialog = getErrorDialog(activity, i, i2, onCancelListener);
        if (errorDialog == null) {
            return false;
        }
        c(activity, errorDialog, "GooglePlayServicesErrorDialog", onCancelListener);
        return true;
    }

    public boolean showErrorDialogFragment(Activity activity, int i, int i2) {
        return showErrorDialogFragment(activity, i, i2, (DialogInterface.OnCancelListener) null);
    }

    public Dialog getErrorDialog(Activity activity, int i, int i2, DialogInterface.OnCancelListener onCancelListener) {
        return a(activity, i, new lk2(super.getErrorResolutionIntent(activity, i, "d"), activity, i2, (byte) 0), onCancelListener, null);
    }

    public Dialog getErrorDialog(Fragment fragment, int i, int i2) {
        return getErrorDialog(fragment, i, i2, (DialogInterface.OnCancelListener) null);
    }

    public Dialog getErrorDialog(Activity activity, int i, int i2) {
        return getErrorDialog(activity, i, i2, (DialogInterface.OnCancelListener) null);
    }
}
