package defpackage;

import android.util.Log;
import androidx.activity.result.ActivityResultCallback;
import androidx.fragment.app.Fragment;
import androidx.fragment.app.FragmentManager;
import java.util.ArrayList;
import java.util.Map;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class rc0 implements ActivityResultCallback {
    public final /* synthetic */ byte a;
    public final /* synthetic */ FragmentManager b;

    public /* synthetic */ rc0(FragmentManager fragmentManager, byte b) {
        this.a = b;
        this.b = fragmentManager;
    }

    @Override // androidx.activity.result.ActivityResultCallback
    public final void onActivityResult(Object obj) {
        byte b = this.a;
        FragmentManager fragmentManager = this.b;
        switch (b) {
            case 0:
                Map map = (Map) obj;
                String[] strArr = (String[]) map.keySet().toArray(new String[0]);
                ArrayList arrayList = new ArrayList(map.values());
                int[] iArr = new int[arrayList.size()];
                for (int i = 0; i < arrayList.size(); i++) {
                    iArr[i] = ((Boolean) arrayList.get(i)).booleanValue() ? 0 : -1;
                }
                yc0 yc0Var = (yc0) fragmentManager.H.pollFirst();
                if (yc0Var == null) {
                    Log.w(FragmentManager.TAG, "No permissions were requested for " + this);
                } else {
                    String str = yc0Var.a;
                    int i2 = yc0Var.b;
                    Fragment fragmentC = fragmentManager.c.c(str);
                    if (fragmentC == null) {
                        Log.w(FragmentManager.TAG, "Permission request result delivered for unknown Fragment " + str);
                    } else {
                        fragmentC.onRequestPermissionsResult(i2, strArr, iArr);
                    }
                }
                break;
            case 1:
                d3 d3Var = (d3) obj;
                yc0 yc0Var2 = (yc0) fragmentManager.H.pollLast();
                if (yc0Var2 == null) {
                    Log.w(FragmentManager.TAG, "No Activities were started for result for " + this);
                } else {
                    String str2 = yc0Var2.a;
                    int i3 = yc0Var2.b;
                    Fragment fragmentC2 = fragmentManager.c.c(str2);
                    if (fragmentC2 == null) {
                        Log.w(FragmentManager.TAG, "Activity result delivered for unknown Fragment " + str2);
                    } else {
                        fragmentC2.onActivityResult(i3, d3Var.a, d3Var.b);
                    }
                }
                break;
            default:
                d3 d3Var2 = (d3) obj;
                yc0 yc0Var3 = (yc0) fragmentManager.H.pollFirst();
                if (yc0Var3 == null) {
                    Log.w(FragmentManager.TAG, "No IntentSenders were started for " + this);
                } else {
                    String str3 = yc0Var3.a;
                    int i4 = yc0Var3.b;
                    Fragment fragmentC3 = fragmentManager.c.c(str3);
                    if (fragmentC3 == null) {
                        Log.w(FragmentManager.TAG, "Intent Sender result delivered for unknown Fragment " + str3);
                    } else {
                        fragmentC3.onActivityResult(i4, d3Var2.a, d3Var2.b);
                    }
                }
                break;
        }
    }
}
