package com.android.billingclient.api;

import android.app.PendingIntent;
import android.content.Intent;
import android.content.IntentSender;
import android.os.Bundle;
import android.os.ResultReceiver;
import androidx.activity.ComponentActivity;
import androidx.activity.result.ActivityResultCallback;
import androidx.activity.result.ActivityResultLauncher;
import com.android.billingclient.api.ProxyBillingActivityV2;
import defpackage.gm0;
import defpackage.k3;
import defpackage.rz2;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public class ProxyBillingActivityV2 extends ComponentActivity {
    public ActivityResultLauncher b;
    public ActivityResultLauncher c;
    public ActivityResultLauncher d;
    public ActivityResultLauncher e;
    public ResultReceiver f;
    public ResultReceiver g;
    public ResultReceiver h;
    public ResultReceiver i;

    @Override // androidx.activity.ComponentActivity, androidx.core.app.ComponentActivity, android.app.Activity
    public final void onCreate(Bundle bundle) {
        super.onCreate(bundle);
        this.b = registerForActivityResult(new k3(), new ActivityResultCallback() { // from class: k33
            @Override // androidx.activity.result.ActivityResultCallback
            public final void onActivityResult(Object obj) {
                ProxyBillingActivityV2 proxyBillingActivityV2 = this.zza;
                d3 d3Var = (d3) obj;
                proxyBillingActivityV2.getClass();
                Intent intent = d3Var.b;
                int responseCode = rz2.f(intent, "ProxyBillingActivityV2").getResponseCode();
                ResultReceiver resultReceiver = proxyBillingActivityV2.f;
                if (resultReceiver != null) {
                    resultReceiver.send(responseCode, intent == null ? null : intent.getExtras());
                }
                int i = d3Var.a;
                if (i != -1 || responseCode != 0) {
                    rz2.i("ProxyBillingActivityV2", "Alternative billing only dialog finished with resultCode " + i + " and billing's responseCode: " + responseCode);
                }
                proxyBillingActivityV2.finish();
            }
        });
        this.c = registerForActivityResult(new k3(), new ActivityResultCallback() { // from class: p33
            @Override // androidx.activity.result.ActivityResultCallback
            public final void onActivityResult(Object obj) {
                ProxyBillingActivityV2 proxyBillingActivityV2 = this.zza;
                d3 d3Var = (d3) obj;
                proxyBillingActivityV2.getClass();
                Intent intent = d3Var.b;
                int responseCode = rz2.f(intent, "ProxyBillingActivityV2").getResponseCode();
                ResultReceiver resultReceiver = proxyBillingActivityV2.g;
                if (resultReceiver != null) {
                    resultReceiver.send(responseCode, intent == null ? null : intent.getExtras());
                }
                int i = d3Var.a;
                if (i != -1 || responseCode != 0) {
                    rz2.i("ProxyBillingActivityV2", "External offer dialog finished with resultCode: " + i + " and billing's responseCode: " + responseCode);
                }
                proxyBillingActivityV2.finish();
            }
        });
        this.d = registerForActivityResult(new k3(), new ActivityResultCallback() { // from class: u33
            @Override // androidx.activity.result.ActivityResultCallback
            public final void onActivityResult(Object obj) {
                ProxyBillingActivityV2 proxyBillingActivityV2 = this.zza;
                d3 d3Var = (d3) obj;
                proxyBillingActivityV2.getClass();
                Intent intent = d3Var.b;
                int i = d3Var.a;
                Bundle extras = intent == null ? null : intent.getExtras();
                if (i != -1) {
                    if (extras == null) {
                        extras = new Bundle();
                    }
                    rz2.i("ProxyBillingActivityV2", "External offer flow finished with resultCode: " + i);
                    extras.putInt("INTERNAL_LOG_ERROR_REASON", he3.ERROR_IN_ACTIVITY_RESULT.a);
                    extras.putString("INTERNAL_LOG_ERROR_ADDITIONAL_DETAILS", "External offer flow finished with error resultCode: " + i);
                }
                int responseCode = rz2.f(intent, "ProxyBillingActivityV2").getResponseCode();
                ResultReceiver resultReceiver = proxyBillingActivityV2.h;
                if (resultReceiver != null) {
                    resultReceiver.send(responseCode, extras);
                } else {
                    rz2.i("ProxyBillingActivityV2", "External offer flow result receiver is null");
                }
                if (responseCode != 0) {
                    rz2.i("ProxyBillingActivityV2", "External offer flow finished with billing responseCode: " + responseCode);
                }
                proxyBillingActivityV2.finish();
            }
        });
        this.e = registerForActivityResult(new k3(), new ActivityResultCallback() { // from class: z33
            @Override // androidx.activity.result.ActivityResultCallback
            public final void onActivityResult(Object obj) {
                ProxyBillingActivityV2 proxyBillingActivityV2 = this.zza;
                d3 d3Var = (d3) obj;
                proxyBillingActivityV2.getClass();
                Intent intent = d3Var.b;
                int i = d3Var.a;
                Bundle extras = intent == null ? null : intent.getExtras();
                if (i != -1) {
                    if (extras == null) {
                        extras = new Bundle();
                    }
                    rz2.i("ProxyBillingActivityV2", "Launch external link flow finished with resultCode: " + i);
                    extras.putInt("INTERNAL_LOG_ERROR_REASON", he3.ERROR_IN_ACTIVITY_RESULT.a);
                    extras.putString("INTERNAL_LOG_ERROR_ADDITIONAL_DETAILS", "Launch external link flow finished with error resultCode: " + i);
                }
                int responseCode = rz2.f(intent, "ProxyBillingActivityV2").getResponseCode();
                ResultReceiver resultReceiver = proxyBillingActivityV2.i;
                if (resultReceiver != null) {
                    resultReceiver.send(responseCode, extras);
                } else {
                    rz2.i("ProxyBillingActivityV2", "Launch external link flow result receiver is null");
                }
                if (responseCode != 0) {
                    rz2.i("ProxyBillingActivityV2", "Launch external link flow finished with billing responseCode: " + responseCode);
                }
                proxyBillingActivityV2.finish();
            }
        });
        if (bundle != null) {
            if (bundle.containsKey("alternative_billing_only_dialog_result_receiver")) {
                this.f = (ResultReceiver) bundle.getParcelable("alternative_billing_only_dialog_result_receiver");
            }
            if (bundle.containsKey("external_payment_dialog_result_receiver")) {
                this.g = (ResultReceiver) bundle.getParcelable("external_payment_dialog_result_receiver");
            }
            if (bundle.containsKey("external_offer_flow_result_receiver")) {
                this.h = (ResultReceiver) bundle.getParcelable("external_offer_flow_result_receiver");
            }
            if (bundle.containsKey("launch_external_link_result_receiver")) {
                this.i = (ResultReceiver) bundle.getParcelable("launch_external_link_result_receiver");
                return;
            }
            return;
        }
        rz2.h("ProxyBillingActivityV2", "Launching Play Store billing dialog");
        if (getIntent().hasExtra("ALTERNATIVE_BILLING_ONLY_DIALOG_INTENT")) {
            PendingIntent pendingIntent = (PendingIntent) getIntent().getParcelableExtra("ALTERNATIVE_BILLING_ONLY_DIALOG_INTENT");
            this.f = (ResultReceiver) getIntent().getParcelableExtra("alternative_billing_only_dialog_result_receiver");
            ActivityResultLauncher activityResultLauncher = this.b;
            pendingIntent.getClass();
            IntentSender intentSender = pendingIntent.getIntentSender();
            intentSender.getClass();
            activityResultLauncher.launch(new gm0(intentSender, null, 0, 0));
            return;
        }
        if (getIntent().hasExtra("external_payment_dialog_pending_intent")) {
            PendingIntent pendingIntent2 = (PendingIntent) getIntent().getParcelableExtra("external_payment_dialog_pending_intent");
            this.g = (ResultReceiver) getIntent().getParcelableExtra("external_payment_dialog_result_receiver");
            ActivityResultLauncher activityResultLauncher2 = this.c;
            pendingIntent2.getClass();
            IntentSender intentSender2 = pendingIntent2.getIntentSender();
            intentSender2.getClass();
            activityResultLauncher2.launch(new gm0(intentSender2, null, 0, 0));
            return;
        }
        if (getIntent().hasExtra("external_offer_flow_pending_intent")) {
            PendingIntent pendingIntent3 = (PendingIntent) getIntent().getParcelableExtra("external_offer_flow_pending_intent");
            this.h = (ResultReceiver) getIntent().getParcelableExtra("external_offer_flow_result_receiver");
            ActivityResultLauncher activityResultLauncher3 = this.d;
            pendingIntent3.getClass();
            IntentSender intentSender3 = pendingIntent3.getIntentSender();
            intentSender3.getClass();
            activityResultLauncher3.launch(new gm0(intentSender3, null, 0, 0));
            return;
        }
        if (getIntent().hasExtra("launch_external_link_flow_pending_intent")) {
            PendingIntent pendingIntent4 = (PendingIntent) getIntent().getParcelableExtra("launch_external_link_flow_pending_intent");
            this.i = (ResultReceiver) getIntent().getParcelableExtra("launch_external_link_result_receiver");
            ActivityResultLauncher activityResultLauncher4 = this.e;
            pendingIntent4.getClass();
            IntentSender intentSender4 = pendingIntent4.getIntentSender();
            intentSender4.getClass();
            activityResultLauncher4.launch(new gm0(intentSender4, null, 0, 0));
        }
    }

    @Override // androidx.activity.ComponentActivity, androidx.core.app.ComponentActivity, android.app.Activity
    public final void onSaveInstanceState(Bundle bundle) {
        super.onSaveInstanceState(bundle);
        ResultReceiver resultReceiver = this.f;
        if (resultReceiver != null) {
            bundle.putParcelable("alternative_billing_only_dialog_result_receiver", resultReceiver);
        }
        ResultReceiver resultReceiver2 = this.g;
        if (resultReceiver2 != null) {
            bundle.putParcelable("external_payment_dialog_result_receiver", resultReceiver2);
        }
        ResultReceiver resultReceiver3 = this.h;
        if (resultReceiver3 != null) {
            bundle.putParcelable("external_offer_flow_result_receiver", resultReceiver3);
        }
        ResultReceiver resultReceiver4 = this.i;
        if (resultReceiver4 != null) {
            bundle.putParcelable("launch_external_link_result_receiver", resultReceiver4);
        }
    }
}
