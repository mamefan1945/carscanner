package defpackage;

import android.os.Bundle;
import androidx.activity.ComponentActivity;
import androidx.fragment.app.FragmentManager;
import androidx.navigation.NavHostController;
import androidx.navigation.fragment.NavHostFragment;
import androidx.savedstate.SavedStateRegistry;
import java.util.ArrayList;
import java.util.Arrays;
import java.util.LinkedHashMap;
import java.util.Map;
import kotlinx.coroutines.flow.MutableStateFlow;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final /* synthetic */ class vp implements SavedStateRegistry.SavedStateProvider {
    public final /* synthetic */ byte a;
    public final /* synthetic */ Object b;

    public /* synthetic */ vp(Object obj, byte b) {
        this.a = b;
        this.b = obj;
    }

    @Override // androidx.savedstate.SavedStateRegistry.SavedStateProvider
    public final Bundle saveState() {
        z91[] z91VarArr;
        byte b = this.a;
        Object obj = this.b;
        switch (b) {
            case 0:
                return ComponentActivity.b((ComponentActivity) obj);
            case 1:
                return ((FragmentManager) obj).S();
            case 2:
                Bundle bundleSaveState = ((NavHostController) obj).saveState();
                if (bundleSaveState != null) {
                    return bundleSaveState;
                }
                Bundle bundle = Bundle.EMPTY;
                bundle.getClass();
                return bundle;
            case 3:
                return NavHostFragment.f((NavHostFragment) obj);
            default:
                iq1 iq1Var = (iq1) obj;
                for (Map.Entry entry : wv0.E(iq1Var.d).entrySet()) {
                    iq1Var.b((String) entry.getKey(), ((MutableStateFlow) entry.getValue()).getValue());
                }
                for (Map.Entry entry2 : wv0.E(iq1Var.b).entrySet()) {
                    iq1Var.b((String) entry2.getKey(), ((SavedStateRegistry.SavedStateProvider) entry2.getValue()).saveState());
                }
                LinkedHashMap linkedHashMap = iq1Var.a;
                if (linkedHashMap.isEmpty()) {
                    z91VarArr = new z91[0];
                } else {
                    ArrayList arrayList = new ArrayList(linkedHashMap.size());
                    for (Map.Entry entry3 : linkedHashMap.entrySet()) {
                        arrayList.add(new z91((String) entry3.getKey(), entry3.getValue()));
                    }
                    z91VarArr = (z91[]) arrayList.toArray(new z91[0]);
                }
                return ah2.a((z91[]) Arrays.copyOf(z91VarArr, z91VarArr.length));
        }
    }
}
