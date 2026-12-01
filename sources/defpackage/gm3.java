package defpackage;

import android.content.BroadcastReceiver;
import android.content.Context;
import android.content.Intent;
import android.content.IntentFilter;
import android.os.Build;
import android.os.Bundle;
import com.android.billingclient.api.BillingResult;
import com.android.billingclient.api.Purchase;
import com.android.billingclient.api.PurchasesUpdatedListener;
import com.android.billingclient.api.UserChoiceBillingListener;
import com.android.billingclient.api.UserChoiceDetails;
import com.android.billingclient.api.f;
import java.util.ArrayList;
import org.json.JSONException;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class gm3 extends BroadcastReceiver {
    public boolean a;
    public final boolean b;
    public final /* synthetic */ nm3 c;

    public gm3(nm3 nm3Var, boolean z) {
        this.c = nm3Var;
        this.b = z;
    }

    public final synchronized void a(Context context, IntentFilter intentFilter) {
        try {
            if (this.a) {
                return;
            }
            if (Build.VERSION.SDK_INT >= 33) {
                context.registerReceiver(this, intentFilter, true != this.b ? 4 : 2);
            } else {
                context.registerReceiver(this, intentFilter);
            }
            this.a = true;
        } catch (Throwable th) {
            throw th;
        }
    }

    public final synchronized void b(Context context) {
        if (!this.a) {
            rz2.i("BillingBroadcastManager", "Receiver is not registered.");
        } else {
            context.unregisterReceiver(this);
            this.a = false;
        }
    }

    public final void c(Bundle bundle, BillingResult billingResult, int i, oe3 oe3Var, long j, boolean z) {
        try {
            byte[] byteArray = bundle.getByteArray("FAILURE_LOGGING_PAYLOAD");
            u13 u13Var = this.c.d;
            if (byteArray == null) {
                ((k23) u13Var).g(r13.b(he3.BILLING_RESULT_RECEIVED_FROM_PHONESKY, i, billingResult, null, oe3Var), j, z);
                return;
            }
            byte[] byteArray2 = bundle.getByteArray("FAILURE_LOGGING_PAYLOAD");
            int i2 = n93.zzb;
            synchronized (n93.class) {
                int i3 = n93.zzb;
                int i4 = e63.zza;
                ia3.l();
                int i5 = n93.zzb;
            }
            ((k23) u13Var).g(xd3.w(byteArray2, null), j, z);
        } catch (Throwable unused) {
            rz2.i("BillingBroadcastManager", "Failed parsing Api failure.");
        }
    }

    /* JADX WARN: Code duplicated, block: B:19:0x0042  */
    /* JADX WARN: Code duplicated, block: B:94:0x0224  */
    /* JADX WARN: Code duplicated, block: B:95:0x022e  */
    @Override // android.content.BroadcastReceiver
    public final void onReceive(Context context, Intent intent) {
        oe3 oe3Var;
        BillingResult billingResultF;
        int iIntValue;
        nm3 nm3Var = this.c;
        PurchasesUpdatedListener purchasesUpdatedListener = nm3Var.b;
        u13 u13Var = nm3Var.d;
        String action = intent.getAction();
        int iHashCode = action.hashCode();
        if (iHashCode != -1484087650) {
            if (iHashCode != -337612916) {
                if (iHashCode == 345207161 && action.equals("com.android.vending.billing.ALTERNATIVE_BILLING")) {
                    oe3Var = oe3.ALTERNATIVE_BILLING_ACTION;
                } else {
                    oe3Var = oe3.BROADCAST_ACTION_UNSPECIFIED;
                }
            } else if (action.equals("com.android.vending.billing.LOCAL_BROADCAST_PURCHASES_UPDATED")) {
                oe3Var = oe3.LOCAL_PURCHASES_UPDATED_ACTION;
            } else {
                oe3Var = oe3.BROADCAST_ACTION_UNSPECIFIED;
            }
        } else if (action.equals("com.android.vending.billing.PURCHASES_UPDATED")) {
            oe3Var = oe3.PURCHASES_UPDATED_ACTION;
        } else {
            oe3Var = oe3.BROADCAST_ACTION_UNSPECIFIED;
        }
        oe3 oe3Var2 = oe3Var;
        oe3 oe3Var3 = oe3.LOCAL_PURCHASES_UPDATED_ACTION;
        int i = (oe3Var2.equals(oe3Var3) || oe3Var2.equals(oe3.ALTERNATIVE_BILLING_ACTION)) ? 2 : oe3Var2.equals(oe3.PURCHASES_UPDATED_ACTION) ? 32 : 1;
        Bundle extras = intent.getExtras();
        ArrayList arrayList = null;
        if (extras == null) {
            rz2.i("BillingBroadcastManager", "Bundle is null.");
            he3 he3Var = he3.NULL_BUNDLE_IN_BROADCAST_RECEIVER;
            BillingResult billingResult = f.h;
            ((k23) u13Var).d(r13.b(he3Var, i, billingResult, null, oe3Var2));
            if (purchasesUpdatedListener != null) {
                purchasesUpdatedListener.onPurchasesUpdated(billingResult, null);
                return;
            }
            return;
        }
        if (i == 2) {
            int i2 = rz2.zza;
            BillingResult.Builder builderNewBuilder = BillingResult.newBuilder();
            builderNewBuilder.setResponseCode(rz2.a(intent.getExtras(), "BillingBroadcastManager"));
            Bundle extras2 = intent.getExtras();
            if (extras2 == null) {
                rz2.i("BillingBroadcastManager", "Unexpected null bundle received!");
            } else {
                Object obj = extras2.get("SUB_RESPONSE_CODE");
                if (obj == null) {
                    rz2.h("BillingBroadcastManager", "getOnPurchasesUpdatedSubResponseCodeFromBundle() got null response code, assuming OK");
                } else {
                    if (obj instanceof Integer) {
                        iIntValue = ((Integer) obj).intValue();
                    } else {
                        rz2.i("BillingBroadcastManager", "Unexpected type for bundle sub response code: ".concat(obj.getClass().getName()));
                    }
                    builderNewBuilder.setOnPurchasesUpdatedSubResponseCode(iIntValue);
                    builderNewBuilder.setDebugMessage(rz2.g(intent.getExtras(), "BillingBroadcastManager"));
                    billingResultF = builderNewBuilder.build();
                }
            }
            iIntValue = 0;
            builderNewBuilder.setOnPurchasesUpdatedSubResponseCode(iIntValue);
            builderNewBuilder.setDebugMessage(rz2.g(intent.getExtras(), "BillingBroadcastManager"));
            billingResultF = builderNewBuilder.build();
        } else {
            billingResultF = rz2.f(intent, "BillingBroadcastManager");
        }
        long j = extras.getLong("billingClientTransactionId", 0L);
        boolean z = extras.getBoolean("wasServiceAutoReconnected", false);
        if (oe3Var2.equals(oe3.PURCHASES_UPDATED_ACTION) || oe3Var2.equals(oe3Var3)) {
            BillingResult billingResult2 = billingResultF;
            int i3 = i;
            ArrayList<String> stringArrayList = extras.getStringArrayList("INAPP_PURCHASE_DATA_LIST");
            ArrayList<String> stringArrayList2 = extras.getStringArrayList("INAPP_DATA_SIGNATURE_LIST");
            ArrayList arrayList2 = new ArrayList();
            if (stringArrayList == null || stringArrayList2 == null) {
                Purchase purchaseK = rz2.k(extras.getString("INAPP_PURCHASE_DATA"), extras.getString("INAPP_DATA_SIGNATURE"));
                if (purchaseK == null) {
                    rz2.h("BillingHelper", "Couldn't find single purchase data as well.");
                } else {
                    arrayList2.add(purchaseK);
                }
                if (billingResult2.getResponseCode() == 0) {
                    ((k23) u13Var).i(r13.c(i3, oe3Var2), j, z);
                } else {
                    c(extras, billingResult2, i3, oe3Var2, j, z);
                }
                purchasesUpdatedListener.onPurchasesUpdated(billingResult2, arrayList);
                return;
            }
            rz2.h("BillingHelper", "Found purchase list of " + stringArrayList.size() + " items");
            for (int i4 = 0; i4 < stringArrayList.size() && i4 < stringArrayList2.size(); i4++) {
                Purchase purchaseK2 = rz2.k(stringArrayList.get(i4), stringArrayList2.get(i4));
                if (purchaseK2 != null) {
                    arrayList2.add(purchaseK2);
                }
            }
            arrayList = arrayList2;
            if (billingResult2.getResponseCode() == 0) {
                ((k23) u13Var).i(r13.c(i3, oe3Var2), j, z);
            } else {
                c(extras, billingResult2, i3, oe3Var2, j, z);
            }
            purchasesUpdatedListener.onPurchasesUpdated(billingResult2, arrayList);
            return;
        }
        if (oe3Var2.equals(oe3.ALTERNATIVE_BILLING_ACTION)) {
            if (billingResultF.getResponseCode() != 0) {
                BillingResult billingResult3 = billingResultF;
                c(extras, billingResult3, i, oe3Var2, j, z);
                nw2 nw2Var = hx2.b;
                purchasesUpdatedListener.onPurchasesUpdated(billingResult3, nz2.e);
                return;
            }
            int i5 = i;
            UserChoiceBillingListener userChoiceBillingListener = nm3Var.c;
            if (userChoiceBillingListener == null) {
                rz2.i("BillingBroadcastManager", "AlternativeBillingListener and UserChoiceBillingListener is null.");
                he3 he3Var2 = he3.MISSING_USER_CHOICE_BILLING_LISTENER;
                BillingResult billingResult4 = f.h;
                ((k23) u13Var).g(r13.b(he3Var2, i5, billingResult4, null, oe3Var2), j, z);
                nw2 nw2Var2 = hx2.b;
                purchasesUpdatedListener.onPurchasesUpdated(billingResult4, nz2.e);
                return;
            }
            String string = extras.getString("ALTERNATIVE_BILLING_USER_CHOICE_DATA");
            if (string == null) {
                rz2.i("BillingBroadcastManager", "Couldn't find alternative billing user choice data in bundle.");
                he3 he3Var3 = he3.MISSING_ALTERNATIVE_BILLING_USER_CHOICE_DATA;
                BillingResult billingResult5 = f.h;
                ((k23) u13Var).g(r13.b(he3Var3, i5, billingResult5, null, oe3Var2), j, z);
                nw2 nw2Var3 = hx2.b;
                purchasesUpdatedListener.onPurchasesUpdated(billingResult5, nz2.e);
                return;
            }
            try {
                userChoiceBillingListener.userSelectedAlternativeBilling(new UserChoiceDetails(string));
                ((k23) u13Var).i(r13.c(i5, oe3Var2), j, z);
            } catch (JSONException unused) {
                rz2.i("BillingBroadcastManager", "Error when parsing invalid user choice data: [" + string + "]");
                he3 he3Var4 = he3.INVALID_ALTERNATIVE_BILLING_USER_CHOICE_DATA;
                BillingResult billingResult6 = f.h;
                ((k23) u13Var).g(r13.b(he3Var4, i5, billingResult6, null, oe3Var2), j, z);
                nw2 nw2Var4 = hx2.b;
                purchasesUpdatedListener.onPurchasesUpdated(billingResult6, nz2.e);
            }
        }
    }
}
