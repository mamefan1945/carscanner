package defpackage;

import android.app.Application;
import android.content.Context;
import android.content.SharedPreferences;
import android.content.pm.PackageManager;
import android.os.Bundle;
import android.text.TextUtils;
import android.util.Log;
import android.util.SparseArray;
import androidx.work.RunnableScheduler;
import com.google.android.ump.ConsentInformation;
import java.lang.reflect.Method;
import java.util.HashMap;
import java.util.HashSet;
import java.util.Iterator;
import java.util.LinkedHashMap;
import java.util.Map;
import java.util.concurrent.Executor;
import java.util.concurrent.atomic.AtomicReference;
import kotlinx.serialization.KSerializer;
import org.json.JSONArray;
import org.json.JSONObject;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class vn implements yl3, h43, x23 {
    public final /* synthetic */ byte a;
    public Object b;
    public Object c;
    public Object d;
    public Object e;

    public vn(byte b) {
        this.a = b;
        switch (b) {
            case 3:
                this.d = new ib(0);
                this.b = new SparseArray();
                this.c = new tu0();
                this.e = new ib(0);
                break;
            default:
                this.e = kv1.zaa;
                break;
        }
    }

    @Override // defpackage.x23
    /* JADX INFO: renamed from: a */
    public Object mo70a() {
        switch (this.a) {
            case 6:
                return new rr2((Context) ((qw2) ((qw2) this.d).b).b, (iu2) ((x23) this.b).mo70a(), (ng3) ((x23) this.c).mo70a(), (h13) ((x23) this.e).mo70a());
            case 7:
                Object objMo70a = ((x23) this.d).mo70a();
                q23 q23VarB = q23.b((l03) this.b);
                Object objMo70a2 = ((x23) this.c).mo70a();
                q23.b((x23) this.e);
                return new u43((iu2) objMo70a, q23VarB, (j23) objMo70a2);
            default:
                Object objMo70a3 = ((x23) this.d).mo70a();
                Object objMo70a4 = ((x23) this.b).mo70a();
                return new e53((u43) objMo70a3, (iu2) objMo70a4, (by2) ((x23) this.c).mo70a(), (ml2) ((x23) this.e).mo70a());
        }
    }

    /* JADX WARN: Can't fix incorrect switch cases order, some code will duplicate */
    /* JADX WARN: Code duplicated, block: B:100:0x0284  */
    /* JADX WARN: Code duplicated, block: B:102:0x0287  */
    /* JADX WARN: Code duplicated, block: B:105:0x02a0  */
    /* JADX WARN: Code duplicated, block: B:108:0x02a7  */
    /* JADX WARN: Code duplicated, block: B:112:0x02b7  */
    /* JADX WARN: Code duplicated, block: B:113:0x02ba  */
    /* JADX WARN: Code duplicated, block: B:115:0x02be  */
    /* JADX WARN: Code duplicated, block: B:116:0x02c1  */
    /* JADX WARN: Code duplicated, block: B:118:0x02c4  */
    /* JADX WARN: Code duplicated, block: B:119:0x02ca  */
    /* JADX WARN: Code duplicated, block: B:121:0x02ce  */
    /* JADX WARN: Code duplicated, block: B:123:0x02d7  */
    /* JADX WARN: Code duplicated, block: B:125:0x02de  */
    /* JADX WARN: Code duplicated, block: B:127:0x02e4  */
    /* JADX WARN: Code duplicated, block: B:138:0x0306  */
    /* JADX WARN: Code duplicated, block: B:139:0x030c  */
    /* JADX WARN: Code duplicated, block: B:140:0x0312  */
    /* JADX WARN: Code duplicated, block: B:141:0x031c  */
    /* JADX WARN: Code duplicated, block: B:94:0x0273  */
    /* JADX WARN: Code duplicated, block: B:96:0x027a  */
    /* JADX WARN: Code duplicated, block: B:98:0x0281  */
    /* JADX WARN: Failed to find 'out' block for switch in B:77:0x022c. Please report as an issue. */
    /* JADX WARN: Instruction removed from duplicated block: B:102:0x0287, please report this as an issue */
    /* JADX WARN: Instruction removed from duplicated block: B:94:0x0273, please report this as an issue */
    /* JADX WARN: Multi-variable type inference failed */
    /* JADX WARN: Type inference failed for: r0v14 */
    /* JADX WARN: Type inference failed for: r0v23 */
    /* JADX WARN: Type inference failed for: r0v25 */
    /* JADX WARN: Type inference failed for: r0v26 */
    /* JADX WARN: Type inference failed for: r0v63 */
    @Override // defpackage.h43
    public boolean b(String str, JSONObject jSONObject) {
        HashMap map;
        HashMap map2;
        char c;
        ?? BooleanValue;
        String str2;
        Integer num;
        String str3;
        String str4;
        String str5;
        int iIntValue;
        Object obj;
        Object obj2;
        hp2 hp2Var = (hp2) this.b;
        Application application = (Application) this.d;
        int iHashCode = str.hashCode();
        if (iHashCode == 94746189) {
            if (!str.equals("clear")) {
                return false;
            }
            JSONArray jSONArrayOptJSONArray = jSONObject.optJSONArray("keys");
            if (jSONArrayOptJSONArray == null || jSONArrayOptJSONArray.length() == 0) {
                Log.d("UserMessagingPlatform", "Action[clear]: wrong args.".concat(String.valueOf(jSONObject.toString())));
                return true;
            }
            HashSet hashSet = new HashSet();
            int length = jSONArrayOptJSONArray.length();
            for (int i = 0; i < length; i++) {
                String strOptString = jSONArrayOptJSONArray.optString(i);
                if (TextUtils.isEmpty(strOptString)) {
                    Log.d("UserMessagingPlatform", "Action[clear]: empty key at index: " + i);
                } else {
                    hashSet.add(strOptString);
                }
            }
            ia3.m(application, hashSet);
            return true;
        }
        if (iHashCode != 113399775 || !str.equals("write")) {
            return false;
        }
        f33 f33Var = new f33(application);
        Iterator<String> itKeys = jSONObject.keys();
        while (true) {
            boolean zHasNext = itKeys.hasNext();
            map = f33Var.c;
            map2 = f33Var.a;
            if (!zHasNext) {
                break;
            }
            String next = itKeys.next();
            Object objOpt = jSONObject.opt(next);
            Log.d("UserMessagingPlatform", "Writing to storage: [" + next + "] " + String.valueOf(objOpt));
            Context context = f33Var.b;
            c33 c33VarJ = ia3.j(context, next);
            if (c33VarJ != null) {
                String str6 = c33VarJ.zza;
                if (!map.containsKey(str6)) {
                    map.put(str6, context.getSharedPreferences(str6, 0).edit());
                }
                SharedPreferences.Editor editor = (SharedPreferences.Editor) map.get(str6);
                if (objOpt instanceof Integer) {
                    Integer num2 = (Integer) objOpt;
                    String str7 = c33VarJ.zzb;
                    editor.putInt(str7, num2.intValue());
                    if (f33.d.contains(str7)) {
                        map2.put(str7, num2);
                    }
                } else if (objOpt instanceof Long) {
                    editor.putLong(c33VarJ.zzb, ((Long) objOpt).longValue());
                } else if (objOpt instanceof Double) {
                    editor.putFloat(c33VarJ.zzb, ((Double) objOpt).floatValue());
                } else if (objOpt instanceof Float) {
                    editor.putFloat(c33VarJ.zzb, ((Float) objOpt).floatValue());
                } else if (objOpt instanceof Boolean) {
                    editor.putBoolean(c33VarJ.zzb, ((Boolean) objOpt).booleanValue());
                } else if (objOpt instanceof String) {
                    editor.putString(c33VarJ.zzb, (String) objOpt);
                }
                hp2Var.c.add(next);
            }
            Log.d("UserMessagingPlatform", "Failed writing key: ".concat(String.valueOf(next)));
        }
        hp2Var.b.edit().putStringSet("written_values", hp2Var.c).commit();
        Iterator it = map.values().iterator();
        while (it.hasNext()) {
            ((SharedPreferences.Editor) it.next()).commit();
        }
        if (map2.size() <= 1) {
            return true;
        }
        qg3 qg3Var = (qg3) this.c;
        oo2 oo2Var = qg3Var.a;
        AtomicReference atomicReference = oo2Var.g;
        AtomicReference atomicReference2 = oo2Var.f;
        AtomicReference atomicReference3 = oo2Var.e;
        AtomicReference atomicReference4 = oo2Var.d;
        AtomicReference atomicReference5 = oo2Var.c;
        AtomicReference atomicReference6 = oo2Var.b;
        if (atomicReference.get() != null) {
            c = 0;
            BooleanValue = ((Boolean) atomicReference.get()).booleanValue();
        } else {
            Context context2 = oo2Var.a;
            if (context2 == null) {
                atomicReference.set(Boolean.FALSE);
                BooleanValue = 0;
                c = 0;
            } else {
                try {
                    Class<?> cls = Class.forName("com.google.firebase.analytics.FirebaseAnalytics");
                    c = 0;
                    try {
                        atomicReference6.set(cls.getDeclaredMethod("getInstance", Context.class).invoke(null, context2));
                        atomicReference5.set(cls.getDeclaredMethod("setConsent", Map.class));
                        Class<?> cls2 = Class.forName("com.google.firebase.analytics.FirebaseAnalytics$ConsentStatus");
                        Class<?> cls3 = Class.forName("com.google.firebase.analytics.FirebaseAnalytics$ConsentType");
                        Method declaredMethod = cls2.getDeclaredMethod("valueOf", String.class);
                        Method declaredMethod2 = cls3.getDeclaredMethod("valueOf", String.class);
                        atomicReference4.set(declaredMethod);
                        atomicReference3.set(declaredMethod2);
                        atomicReference.set(Boolean.TRUE);
                        BooleanValue = 1;
                    } catch (Exception e) {
                        e = e;
                        Log.w("UserMessagingPlatform", "No Firebase class found. ", e);
                        atomicReference.set(Boolean.FALSE);
                        BooleanValue = c;
                    }
                } catch (Exception e2) {
                    e = e2;
                    c = 0;
                }
            }
        }
        if (BooleanValue != 0) {
            Context context3 = qg3Var.b;
            if (atomicReference2.get() == null) {
                try {
                    atomicReference2.set(hi2.a(context3).a(128, context3.getPackageName()).metaData);
                } catch (PackageManager.NameNotFoundException | NullPointerException e3) {
                    Log.w("UserMessagingPlatform", "Failed to get metadata. ", e3);
                }
            }
            String str8 = "IABTCF_gdprApplies";
            Integer num3 = (Integer) map2.get("IABTCF_gdprApplies");
            HashMap map3 = new HashMap();
            for (String str9 : map2.keySet()) {
                if (!str9.equals(str8)) {
                    switch (str9) {
                        case "UMP_CoMoAdPersonalizationPurposeConsentStatus":
                            str3 = "google_analytics_default_allow_ad_personalization_signals";
                            str4 = "AD_PERSONALIZATION";
                            iIntValue = ((Integer) map2.get(str9)).intValue();
                            if (iIntValue != -1) {
                                num = num3;
                                if (iIntValue != 1) {
                                    map3.put(str4, "GRANTED");
                                    num3 = num;
                                    break;
                                } else {
                                    str2 = str8;
                                    if (iIntValue != 2) {
                                        map3.put(str4, "DENIED");
                                    } else if (iIntValue != 4) {
                                        if (iIntValue != 5) {
                                            Log.w("UserMessagingPlatform", "Invalid CoMo consent status: " + iIntValue);
                                        } else {
                                            if (atomicReference2.get() != null || (obj2 = ((Bundle) atomicReference2.get()).get(str3)) == null) {
                                                obj = null;
                                            } else if (obj2 instanceof Boolean) {
                                                obj = (Boolean) obj2;
                                            } else if (obj2 instanceof String) {
                                                obj = (String) obj2;
                                            } else {
                                                obj = null;
                                            }
                                            if (obj == null) {
                                                Log.w("UserMessagingPlatform", "No default metadata");
                                            } else if (obj instanceof Boolean) {
                                                map3.put(str4, true != ((Boolean) obj).booleanValue() ? "DENIED" : "GRANTED");
                                            } else {
                                                String str10 = str4;
                                                if ((obj instanceof String) || !obj.equals("eu_consent_policy") || (!(str10.equals("AD_PERSONALIZATION") || str10.equals("AD_USER_DATA")) || num == null)) {
                                                    Log.w("UserMessagingPlatform", "Failed to get the default eu_consent_policy value.");
                                                } else {
                                                    map3.put(str10, num.intValue() == 1 ? "DENIED" : "GRANTED");
                                                }
                                            }
                                        }
                                    }
                                }
                            } else {
                                str2 = str8;
                                num = num3;
                            }
                        case "UMP_CoMoAnalyticsStoragePurposeConsentStatus":
                            str3 = "google_analytics_default_allow_analytics_storage";
                            str5 = "ANALYTICS_STORAGE";
                            str4 = str5;
                            iIntValue = ((Integer) map2.get(str9)).intValue();
                            if (iIntValue != -1) {
                                num = num3;
                                if (iIntValue != 1) {
                                    map3.put(str4, "GRANTED");
                                    num3 = num;
                                    break;
                                } else {
                                    str2 = str8;
                                    if (iIntValue != 2) {
                                        map3.put(str4, "DENIED");
                                    } else if (iIntValue != 4) {
                                        if (iIntValue != 5) {
                                            Log.w("UserMessagingPlatform", "Invalid CoMo consent status: " + iIntValue);
                                        } else {
                                            if (atomicReference2.get() != null) {
                                                obj = null;
                                            } else if (obj2 instanceof Boolean) {
                                                obj = (Boolean) obj2;
                                            } else if (obj2 instanceof String) {
                                                obj = (String) obj2;
                                            } else {
                                                obj = null;
                                            }
                                            if (obj == null) {
                                                Log.w("UserMessagingPlatform", "No default metadata");
                                            } else if (obj instanceof Boolean) {
                                                map3.put(str4, true != ((Boolean) obj).booleanValue() ? "DENIED" : "GRANTED");
                                            } else {
                                                String str11 = str4;
                                                if (obj instanceof String) {
                                                    Log.w("UserMessagingPlatform", "Failed to get the default eu_consent_policy value.");
                                                } else {
                                                    Log.w("UserMessagingPlatform", "Failed to get the default eu_consent_policy value.");
                                                }
                                            }
                                        }
                                    }
                                }
                            } else {
                                str2 = str8;
                                num = num3;
                            }
                        case "UMP_CoMoAdStoragePurposeConsentStatus":
                            str3 = "google_analytics_default_allow_ad_storage";
                            str5 = "AD_STORAGE";
                            str4 = str5;
                            iIntValue = ((Integer) map2.get(str9)).intValue();
                            if (iIntValue != -1) {
                                num = num3;
                                if (iIntValue != 1) {
                                    map3.put(str4, "GRANTED");
                                    num3 = num;
                                    break;
                                } else {
                                    str2 = str8;
                                    if (iIntValue != 2) {
                                        map3.put(str4, "DENIED");
                                    } else if (iIntValue != 4) {
                                        if (iIntValue != 5) {
                                            Log.w("UserMessagingPlatform", "Invalid CoMo consent status: " + iIntValue);
                                        } else {
                                            if (atomicReference2.get() != null) {
                                                obj = null;
                                            } else if (obj2 instanceof Boolean) {
                                                obj = (Boolean) obj2;
                                            } else if (obj2 instanceof String) {
                                                obj = (String) obj2;
                                            } else {
                                                obj = null;
                                            }
                                            if (obj == null) {
                                                Log.w("UserMessagingPlatform", "No default metadata");
                                            } else if (obj instanceof Boolean) {
                                                map3.put(str4, true != ((Boolean) obj).booleanValue() ? "DENIED" : "GRANTED");
                                            } else {
                                                String str12 = str4;
                                                if (obj instanceof String) {
                                                    Log.w("UserMessagingPlatform", "Failed to get the default eu_consent_policy value.");
                                                } else {
                                                    Log.w("UserMessagingPlatform", "Failed to get the default eu_consent_policy value.");
                                                }
                                            }
                                        }
                                    }
                                }
                            } else {
                                str2 = str8;
                                num = num3;
                            }
                        case "UMP_CoMoAdUserDataPurposeConsentStatus":
                            str3 = "google_analytics_default_allow_ad_user_data";
                            str4 = "AD_USER_DATA";
                            iIntValue = ((Integer) map2.get(str9)).intValue();
                            if (iIntValue != -1) {
                                num = num3;
                                if (iIntValue != 1) {
                                    map3.put(str4, "GRANTED");
                                    num3 = num;
                                    break;
                                } else {
                                    str2 = str8;
                                    if (iIntValue != 2) {
                                        map3.put(str4, "DENIED");
                                    } else if (iIntValue != 4) {
                                        if (iIntValue != 5) {
                                            Log.w("UserMessagingPlatform", "Invalid CoMo consent status: " + iIntValue);
                                        } else {
                                            if (atomicReference2.get() != null) {
                                                obj = null;
                                            } else if (obj2 instanceof Boolean) {
                                                obj = (Boolean) obj2;
                                            } else if (obj2 instanceof String) {
                                                obj = (String) obj2;
                                            } else {
                                                obj = null;
                                            }
                                            if (obj == null) {
                                                Log.w("UserMessagingPlatform", "No default metadata");
                                            } else if (obj instanceof Boolean) {
                                                map3.put(str4, true != ((Boolean) obj).booleanValue() ? "DENIED" : "GRANTED");
                                            } else {
                                                String str13 = str4;
                                                if (obj instanceof String) {
                                                    Log.w("UserMessagingPlatform", "Failed to get the default eu_consent_policy value.");
                                                } else {
                                                    Log.w("UserMessagingPlatform", "Failed to get the default eu_consent_policy value.");
                                                }
                                            }
                                        }
                                    }
                                }
                            } else {
                                str2 = str8;
                                num = num3;
                            }
                        default:
                            str2 = str8;
                            num = num3;
                    }
                }
            }
            Log.d("UserMessagingPlatform", "Update Firebase: ".concat(map3.toString()));
            HashMap map4 = new HashMap();
            for (String str14 : map3.keySet()) {
                try {
                    Method method = (Method) atomicReference3.get();
                    Object[] objArr = new Object[1];
                    objArr[c] = str14;
                    try {
                        Enum r4 = (Enum) method.invoke(null, objArr);
                        Method method2 = (Method) atomicReference4.get();
                        Object[] objArr2 = new Object[1];
                        objArr2[c] = map3.get(str14);
                        try {
                            map4.put(r4, (Enum) method2.invoke(null, objArr2));
                        } catch (Exception e4) {
                            e = e4;
                            Log.w("UserMessagingPlatform", "Failed to invoke the Firebase static method.", e);
                        }
                    } catch (Exception e5) {
                        e = e5;
                    }
                } catch (Exception e6) {
                    e = e6;
                }
            }
            if (atomicReference5.get() != null && !map4.isEmpty()) {
                try {
                    Method method3 = (Method) atomicReference5.get();
                    Object obj3 = atomicReference6.get();
                    Object[] objArr3 = new Object[1];
                    objArr3[c] = map4;
                    method3.invoke(obj3, objArr3);
                } catch (Exception e7) {
                    Log.w("UserMessagingPlatform", "Failed to invoke Firebase method. ", e7);
                }
            }
        }
        map2.clear();
        return true;
    }

    public void c(sx1 sx1Var) {
        Runnable runnable;
        sx1Var.getClass();
        synchronized (this.c) {
            runnable = (Runnable) ((LinkedHashMap) this.e).remove(sx1Var);
        }
        if (runnable != null) {
            ((RunnableScheduler) this.d).b(runnable);
        }
    }

    public void d(sx1 sx1Var) {
        sx1Var.getClass();
        e8 e8Var = new e8((Object) this, (Object) sx1Var, (byte) 20);
        synchronized (this.c) {
        }
        ((RunnableScheduler) this.d).a(e8Var, 5400000L);
    }

    public vn e() {
        return new vn((l73) ((xl3) this.d).zzb(), ((dp2) this.b).zzb(), (hp2) ((xl3) this.c).zzb(), (v23) ((xl3) this.e).zzb(), (byte) 10);
    }

    public zl2 f(e23 e23Var) throws xb3 {
        ConsentInformation.PrivacyOptionsRequirementStatus privacyOptionsRequirementStatus;
        String str;
        hp2 hp2Var = (hp2) this.c;
        v23 v23Var = (v23) this.e;
        int i = e23Var.zzg;
        hp2Var.b.edit().putBoolean("is_pub_misconfigured", i == 8).commit();
        int i2 = i - 1;
        if (i == 0) {
            throw null;
        }
        int i3 = 3;
        switch (i2) {
            case 1:
            case 2:
            case 3:
                break;
            case 4:
                i3 = 2;
                break;
            case 5:
                i3 = 1;
                break;
            case 6:
                throw new xb3(1, "Invalid response from server: ".concat(String.valueOf(e23Var.zzc)));
            case 7:
                throw new xb3(3, "Publisher misconfiguration: ".concat(String.valueOf(e23Var.zzc)));
            default:
                throw new xb3(1, "Invalid response from server.");
        }
        int i4 = e23Var.zzh;
        int i5 = i4 - 1;
        if (i4 == 0) {
            throw null;
        }
        if (i5 == 1) {
            privacyOptionsRequirementStatus = ConsentInformation.PrivacyOptionsRequirementStatus.REQUIRED;
        } else {
            if (i5 != 2) {
                throw new xb3(1, "Invalid response from server.");
            }
            privacyOptionsRequirementStatus = ConsentInformation.PrivacyOptionsRequirementStatus.NOT_REQUIRED;
        }
        String str2 = e23Var.zza;
        ix2 ix2Var = str2 == null ? null : new ix2(e23Var.zzb, str2);
        v23Var.a.set(e23Var.zzf);
        hp2Var.b.edit().putStringSet("stored_info", new HashSet(e23Var.zzd)).commit();
        for (y13 y13Var : e23Var.zze) {
            int i6 = y13Var.zzb;
            int i7 = i6 - 1;
            if (i6 == 0) {
                throw null;
            }
            if (i7 == 0) {
                str = null;
            } else if (i7 == 1) {
                str = "write";
            } else {
                if (i7 != 2) {
                    throw new RuntimeException(null, null);
                }
                str = "clear";
            }
            if (str != null) {
                l73 l73Var = (l73) this.d;
                String str3 = y13Var.zza;
                h43[] h43VarArr = {(vn) this.b};
                l73Var.getClass();
                l73Var.a.execute(new zz2(str, str3, h43VarArr));
            }
        }
        return new zl2(i3, privacyOptionsRequirementStatus, ix2Var);
    }

    @Override // defpackage.yl3
    public /* bridge */ /* synthetic */ Object zzb() {
        switch (this.a) {
            case 4:
                return e();
            default:
                return new ef3((hp2) ((xl3) this.d).zzb(), ((si) this.b).zzb(), (kw2) ((xl3) this.c).zzb(), (v23) ((xl3) this.e).zzb());
        }
    }

    public /* synthetic */ vn(Object obj, Object obj2, Object obj3, Object obj4, byte b) {
        this.a = b;
        this.d = obj;
        this.b = obj2;
        this.c = obj3;
        this.e = obj4;
    }

    public vn(RunnableScheduler runnableScheduler, wg2 wg2Var) {
        this.a = (byte) 2;
        runnableScheduler.getClass();
        this.d = runnableScheduler;
        this.b = wg2Var;
        this.c = new Object();
        this.e = new LinkedHashMap();
    }

    public vn(KSerializer kSerializer) {
        this.a = (byte) 1;
        this.c = "";
        this.e = "";
        this.d = kSerializer;
        this.b = kSerializer.getDescriptor().getSerialName();
    }

    @Override // defpackage.h43
    public Executor a() {
        return (Executor) this.e;
    }
}
