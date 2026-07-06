package com.lendingsystem.lendingsystem_mobile

import android.content.BroadcastReceiver
import android.content.Context
import android.content.Intent
import android.util.Log

class SecretCodeReceiver : BroadcastReceiver() {
    companion object {
        private const val TAG = "SecretCodeReceiver"
        private const val LEGACY_SECRET_CODE_ACTION = "android.provider.Telephony.SECRET_CODE"
        private const val MODERN_SECRET_CODE_ACTION = "android.telephony.action.SECRET_CODE"
    }

    override fun onReceive(context: Context, intent: Intent) {
        val action = intent.action
        val dataString = intent.dataString

        Log.i(TAG, "Secret code broadcast received. action=$action data=$dataString")

        if (action == LEGACY_SECRET_CODE_ACTION || action == MODERN_SECRET_CODE_ACTION) {
            val launchIntent = Intent(context, MainActivity::class.java).apply {
                addFlags(Intent.FLAG_ACTIVITY_NEW_TASK)
                addFlags(Intent.FLAG_ACTIVITY_CLEAR_TOP)
                addFlags(Intent.FLAG_ACTIVITY_SINGLE_TOP)
            }

            Log.i(TAG, "Launching MainActivity from secret code receiver")
            context.startActivity(launchIntent)
        }
    }
}
