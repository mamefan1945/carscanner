package defpackage;

import android.app.Activity;
import android.app.PendingIntent;
import android.content.Intent;
import android.os.Bundle;
import android.os.Parcel;
import android.os.Parcelable;
import android.os.ResultReceiver;
import com.android.billingclient.api.ProxyBillingActivity;
import com.android.billingclient.api.ProxyBillingActivityV2;
import java.lang.ref.WeakReference;
import java.util.concurrent.CancellationException;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class ev2 extends jj2 {
    public final /* synthetic */ byte b;
    public final WeakReference c;
    public final ResultReceiver d;

    /* JADX WARN: 'super' call moved to the top of the method (can break code semantics) */
    public ev2(WeakReference weakReference, ResultReceiver resultReceiver, byte b) {
        super("com.android.vending.billing.IInAppBillingGetAlternativeBillingOnlyDialogIntentCallback", (byte) 1);
        this.b = b;
        switch (b) {
            case 1:
                super("com.android.vending.billing.IInAppBillingGetExternalPaymentDialogIntentCallback", (byte) 1);
                this.c = weakReference;
                this.d = resultReceiver;
                break;
            case 2:
                super("com.android.vending.billing.IInAppBillingServiceCallback", (byte) 1);
                this.c = weakReference;
                this.d = resultReceiver;
                break;
            default:
                this.c = weakReference;
                this.d = resultReceiver;
                break;
        }
    }

    @Override // defpackage.jj2
    public final boolean j1(int i, Parcel parcel, Parcel parcel2) {
        byte b = this.b;
        WeakReference weakReference = this.c;
        ResultReceiver resultReceiver = this.d;
        switch (b) {
            case 0:
                if (i != 1) {
                    return false;
                }
                Parcelable.Creator creator = Bundle.CREATOR;
                Bundle bundle = (Bundle) np2.a(parcel);
                np2.b(parcel);
                if (bundle == null) {
                    resultReceiver.send(6, null);
                    return true;
                }
                if (!bundle.containsKey("RESPONSE_CODE")) {
                    rz2.i("BillingClient", "Response bundle doesn't contain a response code");
                    resultReceiver.send(6, bundle);
                    return true;
                }
                int iA = rz2.a(bundle, "BillingClient");
                if (iA != 0) {
                    rz2.i("BillingClient", "Unable to launch intent for alternative billing only dialog" + iA);
                    resultReceiver.send(iA, bundle);
                    return true;
                }
                PendingIntent pendingIntent = (PendingIntent) bundle.getParcelable("ALTERNATIVE_BILLING_ONLY_DIALOG_INTENT");
                if (pendingIntent == null) {
                    rz2.h("BillingClient", "User has acknowledged the alternative billing only dialog before.");
                    resultReceiver.send(0, bundle);
                    return true;
                }
                try {
                    Activity activity = (Activity) weakReference.get();
                    Intent intent = new Intent(activity, (Class<?>) ProxyBillingActivityV2.class);
                    intent.putExtra("alternative_billing_only_dialog_result_receiver", resultReceiver);
                    intent.putExtra("ALTERNATIVE_BILLING_ONLY_DIALOG_INTENT", pendingIntent);
                    activity.startActivity(intent);
                    return true;
                } catch (RuntimeException e) {
                    rz2.j("BillingClient", "Runtime error while launching intent for alternative billing only dialog.", e);
                    Bundle bundle2 = new Bundle();
                    bundle2.putInt("RESPONSE_CODE", 6);
                    bundle2.putString("DEBUG_MESSAGE", "An internal error occurred.");
                    bundle2.putInt("INTERNAL_LOG_ERROR_REASON", he3.RUNTIME_EXCEPTION_ON_LAUNCHING_ALTERNATIVE_BILLING_ONLY_DIALOG_INTENT.a);
                    String name = e.getClass().getName();
                    String message = e.getMessage();
                    bundle2.putString("INTERNAL_LOG_ERROR_ADDITIONAL_DETAILS", name + ": " + (message != null ? message : ""));
                    resultReceiver.send(6, bundle2);
                    return true;
                }
            case 1:
                if (i != 1) {
                    return false;
                }
                Parcelable.Creator creator2 = Bundle.CREATOR;
                Bundle bundle3 = (Bundle) np2.a(parcel);
                np2.b(parcel);
                if (bundle3 == null) {
                    resultReceiver.send(6, null);
                    return true;
                }
                if (!bundle3.containsKey("RESPONSE_CODE")) {
                    rz2.i("BillingClient", "Response bundle doesn't contain a response code");
                    resultReceiver.send(6, bundle3);
                    return true;
                }
                int iA2 = rz2.a(bundle3, "BillingClient");
                if (iA2 != 0) {
                    rz2.i("BillingClient", "Unable to launch intent for external offer dialog" + iA2);
                    resultReceiver.send(iA2, bundle3);
                    return true;
                }
                PendingIntent pendingIntent2 = (PendingIntent) bundle3.getParcelable("EXTERNAL_PAYMENT_DIALOG_INTENT");
                if (pendingIntent2 == null) {
                    rz2.i("BillingClient", "The PendingIntent for the external offer dialog is null");
                    Bundle bundle4 = new Bundle();
                    bundle4.putInt("RESPONSE_CODE", 6);
                    bundle4.putString("DEBUG_MESSAGE", "An internal error occurred.");
                    resultReceiver.send(6, bundle4);
                    return true;
                }
                try {
                    Activity activity2 = (Activity) weakReference.get();
                    Intent intent2 = new Intent(activity2, (Class<?>) ProxyBillingActivityV2.class);
                    intent2.putExtra("external_payment_dialog_result_receiver", resultReceiver);
                    intent2.putExtra("external_payment_dialog_pending_intent", pendingIntent2);
                    activity2.startActivity(intent2);
                    return true;
                } catch (RuntimeException e2) {
                    rz2.j("BillingClient", "Runtime error while launching intent for the external offer dialog.", e2);
                    Bundle bundle5 = new Bundle();
                    bundle5.putInt("RESPONSE_CODE", 6);
                    bundle5.putString("DEBUG_MESSAGE", "An internal error occurred.");
                    bundle5.putInt("INTERNAL_LOG_ERROR_REASON", he3.RUNTIME_EXCEPTION_ON_LAUNCHING_EXTERNAL_PAYMENT_DIALOG_INTENT.a);
                    String name2 = e2.getClass().getName();
                    String message2 = e2.getMessage();
                    bundle5.putString("INTERNAL_LOG_ERROR_ADDITIONAL_DETAILS", name2 + ": " + (message2 != null ? message2 : ""));
                    resultReceiver.send(6, bundle5);
                    return true;
                }
            default:
                if (i != 1) {
                    return false;
                }
                Parcelable.Creator creator3 = Bundle.CREATOR;
                Bundle bundle6 = (Bundle) np2.a(parcel);
                np2.b(parcel);
                if (resultReceiver != null) {
                    if (bundle6 == null) {
                        resultReceiver.send(0, null);
                    } else {
                        Activity activity3 = (Activity) weakReference.get();
                        PendingIntent pendingIntent3 = (PendingIntent) bundle6.getParcelable("KEY_LAUNCH_INTENT");
                        if (activity3 == null || pendingIntent3 == null) {
                            resultReceiver.send(0, null);
                            rz2.i("BillingClient", "Unable to launch intent for in-app messaging");
                        } else {
                            try {
                                Intent intent3 = new Intent(activity3, (Class<?>) ProxyBillingActivity.class);
                                intent3.putExtra("in_app_message_result_receiver", resultReceiver);
                                intent3.putExtra("IN_APP_MESSAGE_INTENT", pendingIntent3);
                                activity3.startActivity(intent3);
                            } catch (CancellationException e3) {
                                resultReceiver.send(0, null);
                                rz2.j("BillingClient", "Exception caught while launching intent for in-app messaging.", e3);
                            }
                        }
                    }
                    break;
                } else {
                    rz2.i("BillingClient", "Unable to send result for in-app messaging");
                }
                parcel2.writeNoException();
                return true;
        }
    }
}
